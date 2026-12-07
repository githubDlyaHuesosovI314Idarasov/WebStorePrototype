using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Text;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services
{
    public sealed class RedisVerificationService : IVerificationService
    {
        private const String KeyPrefix = "verify:";
        private readonly IDatabase _db;
        private readonly VerificationOptions _options;
        private readonly Byte[] _hmacKey;
        private readonly Byte[] _encryptionKey;

        public RedisVerificationService(IConnectionMultiplexer redis, IOptions<VerificationOptions> options)
        {
            _db = redis.GetDatabase();
            _options = options.Value;
            _hmacKey = ResolveHmacKey(_options.HmacKey);
            _encryptionKey = SHA256.HashData(_hmacKey.Concat(Encoding.UTF8.GetBytes("verification-target")).ToArray());
        }

        public async Task<(StartStatus Status, String? Code)> StartAsync(String userId, VerificationPurpose purpose, String target, CancellationToken ct)
        {
            var targetHash = Hmac(target);
            var cooldownKey = $"{KeyPrefix}cooldown:{purpose}:{userId}";
            var userDayKey = $"{KeyPrefix}day:user:{purpose}:{userId}";
            var targetDayKey = $"{KeyPrefix}day:target:{purpose}:{targetHash}";

            if (await _db.KeyExistsAsync(cooldownKey))
            {
                return (StartStatus.Cooldown, null);
            }

            if (await ReadCounterAsync(userDayKey) >= _options.MaxSendsPerDayUser ||
                await ReadCounterAsync(targetDayKey) >= _options.MaxSendsPerDayTarget)
            {
                return (StartStatus.LimitExceeded, null);
            }

            if (!await _db.StringSetAsync(cooldownKey, 1, _options.ResendCooldown, When.NotExists))
            {
                return (StartStatus.Cooldown, null);
            }

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            var pendingKey = PendingKey(userId, purpose);

            var tx = _db.CreateTransaction();
            var deleteTask = tx.KeyDeleteAsync(pendingKey);
            var setTask = tx.HashSetAsync(pendingKey, new[]
            {
                new HashEntry("target", Protect(target)),
                new HashEntry("hash", CodeHash(userId, purpose, target, code)),
                new HashEntry("attempts", 0)
            });
            var expireTask = tx.KeyExpireAsync(pendingKey, _options.CodeTtl);

            if (!await tx.ExecuteAsync())
            {
                await _db.KeyDeleteAsync(cooldownKey);
                throw new InvalidOperationException("Failed to store verification code.");
            }

            await Task.WhenAll(deleteTask, setTask, expireTask);

            await IncrWithTtlAsync(userDayKey, TimeSpan.FromDays(1));
            await IncrWithTtlAsync(targetDayKey, TimeSpan.FromDays(1));

            return (StartStatus.Sent, code);
        }

        public async Task<(ConfirmStatus Status, String? Target)> ConfirmAsync(String userId, VerificationPurpose purpose, String code, CancellationToken ct)
        {
            var key = PendingKey(userId, purpose);
            if (!await _db.KeyExistsAsync(key))
            {
                return (ConfirmStatus.Invalid, null);
            }

            // Every submitted code counts as an attempt, including a valid one.
            var attempts = await _db.HashIncrementAsync(key, "attempts");
            if (attempts > _options.MaxAttempts)
            {
                await _db.KeyDeleteAsync(key);
                return (ConfirmStatus.TooManyAttempts, null);
            }

            var storedHash = await _db.HashGetAsync(key, "hash");
            var storedTarget = await _db.HashGetAsync(key, "target");
            if (storedHash.IsNullOrEmpty || storedTarget.IsNullOrEmpty)
            {
                await _db.KeyDeleteAsync(key);
                return (ConfirmStatus.Invalid, null);
            }

            var target = Unprotect(storedTarget!);
            if (target is null)
            {
                await _db.KeyDeleteAsync(key);
                return (ConfirmStatus.Invalid, null);
            }

            var expected = Convert.FromHexString(storedHash.ToString());
            var actual = Convert.FromHexString(CodeHash(userId, purpose, target, code));
            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
            {
                if (attempts >= _options.MaxAttempts)
                {
                    await _db.KeyDeleteAsync(key);
                    return (ConfirmStatus.TooManyAttempts, null);
                }

                return (ConfirmStatus.Invalid, null);
            }

            // The code is single-use: only one caller can remove the pending record.
            if (!await _db.KeyDeleteAsync(key))
            {
                return (ConfirmStatus.Invalid, null);
            }

            return (ConfirmStatus.Ok, target);
        }

        private static String PendingKey(String userId, VerificationPurpose purpose)
            => $"{KeyPrefix}pending:{purpose}:{userId}";

        private async Task<Int64> ReadCounterAsync(String key)
        {
            var value = await _db.StringGetAsync(key);
            return value.TryParse(out Int64 parsed) ? parsed : 0;
        }

        private async Task<Int64> IncrWithTtlAsync(String key, TimeSpan ttl)
        {
            var n = await _db.StringIncrementAsync(key);
            if (n == 1)
            {
                await _db.KeyExpireAsync(key, ttl);
            }

            return n;
        }

        private String CodeHash(String userId, VerificationPurpose purpose, String target, String code)
            => Hmac($"{userId}|{purpose}|{target}|{code}");

        private String Hmac(String value)
            => Convert.ToHexString(HMACSHA256.HashData(_hmacKey, Encoding.UTF8.GetBytes(value)));

        private String Protect(String plaintext)
        {
            var nonce = RandomNumberGenerator.GetBytes(12);
            var plainBytes = Encoding.UTF8.GetBytes(plaintext);
            var cipherBytes = new Byte[plainBytes.Length];
            var tag = new Byte[16];

            using (var aes = new AesGcm(_encryptionKey, 16))
            {
                aes.Encrypt(nonce, plainBytes, cipherBytes, tag);
            }

            var payload = new Byte[nonce.Length + cipherBytes.Length + tag.Length];
            Buffer.BlockCopy(nonce, 0, payload, 0, nonce.Length);
            Buffer.BlockCopy(cipherBytes, 0, payload, nonce.Length, cipherBytes.Length);
            Buffer.BlockCopy(tag, 0, payload, nonce.Length + cipherBytes.Length, tag.Length);

            return Convert.ToBase64String(payload);
        }

        private String? Unprotect(String payload)
        {
            try
            {
                var bytes = Convert.FromBase64String(payload);
                if (bytes.Length <= 28)
                {
                    return null;
                }

                var nonce = bytes.AsSpan(0, 12);
                var tag = bytes.AsSpan(bytes.Length - 16, 16);
                var cipher = bytes.AsSpan(12, bytes.Length - 28);
                var plainBytes = new Byte[cipher.Length];

                using var aes = new AesGcm(_encryptionKey, 16);
                aes.Decrypt(nonce, cipher, tag, plainBytes);

                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex) when (ex is FormatException or CryptographicException or ArgumentException)
            {
                return null;
            }
        }

        private static Byte[] ResolveHmacKey(String configured)
        {
            if (String.IsNullOrWhiteSpace(configured))
            {
                throw new InvalidOperationException("Verification:HmacKey is not configured.");
            }

            try
            {
                var decoded = Convert.FromBase64String(configured);
                if (decoded.Length >= 32)
                {
                    return decoded;
                }
            }
            catch (FormatException)
            {
                // Not base64, fall back to the raw UTF-8 representation.
            }

            var raw = Encoding.UTF8.GetBytes(configured);
            if (raw.Length < 32)
            {
                throw new InvalidOperationException("Verification:HmacKey must contain at least 32 bytes of entropy.");
            }

            return raw;
        }
    }
}
