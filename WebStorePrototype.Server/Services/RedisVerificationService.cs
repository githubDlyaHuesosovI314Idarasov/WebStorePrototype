using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Text;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services
{
    public sealed class RedisVerificationService(IConnectionMultiplexer redis, IOptions<VerificationOptions> options) : IVerificationService
    {
        private readonly IDatabase _db = redis.GetDatabase();
        private readonly VerificationOptions _options = options.Value;
        private readonly Byte[] _key = Encoding.UTF8.GetBytes(options.Value.HmacKey);
        private static String PendingKey(String userId, VerificationPurpose purpose) => $"verification:pending:{purpose}:{userId}";

        public async Task<(StartStatus Status, String Code)> StartAsync(String userId, VerificationPurpose purpose, String target, CancellationToken ct)
        {
            if (!await _db.StringSetAsync($"verify:cooldown:{purpose}:{userId}", 1, _options.ResendCooldown, When.NotExists))
            {
                return (StartStatus.Cooldown, null)!;
            }

            if (await IncrWithTtl($"verify:day:user:{purpose}:{userId}", TimeSpan.FromDays(1)) > _options.MaxSendsPerDayUser ||
                await IncrWithTtl($"verify:day:target:{purpose}:{Hmac(target)}", TimeSpan.FromDays(1)) > _options.MaxSendsPerDayTarget)
            {
                return (StartStatus.LimitExceeded, null)!;
            }

            var code = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");
            var key = PendingKey(userId, purpose);

            var tx = _db.CreateTransaction();
            
            var deleteTask = tx.KeyDeleteAsync(key);
            var setTask = tx.HashSetAsync(key, new[]
            {
                new HashEntry("target", target),
                new HashEntry("hash", CodeHash(userId, purpose, target, code)),
                new HashEntry("attempts", 0)
            });
            var expireTask = tx.KeyExpireAsync(key, _options.CodeTtl);
            if (!await tx.ExecuteAsync())
            {
                throw new InvalidOperationException("Failed to store verification code");
            }
            
            await Task.WhenAll(deleteTask, setTask, expireTask);
            return (StartStatus.Sent, code);
        }

        public async Task<(ConfirmStatus Status, string Code)> ConfirmAsync(String userId, VerificationPurpose purpose, String code, CancellationToken ct)
        {
            var key = PendingKey(userId, purpose);
            var entries = await _db.HashGetAllAsync(key);
            if (entries.Length == 0)
            {
                return (ConfirmStatus.Invalid, null)!;
            }

            var map = entries.ToDictionary(e => (String)e.Name!, e => (String)e.Value!);
            var attempts = await _db.HashIncrementAsync(key, "attempts");
            if(attempts > _options.MaxAttempts)
            {
                await _db.KeyDeleteAsync(key);
                return (ConfirmStatus.TooManyAttempts, null)!;
            }

            var expected = Convert.FromHexString(map["hash"]);
            var actual = Convert.FromHexString(CodeHash(userId, purpose, map["target"], code));
            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
            {
                return (ConfirmStatus.Invalid, null)!;
            }

            if (!await _db.KeyDeleteAsync(key))
            {
                return (ConfirmStatus.Invalid, null)!;
            }

            return (ConfirmStatus.Ok, map["target"]);
        }


        private async Task<Int64> IncrWithTtl(String key, TimeSpan ttl)
        {
            var n = await _db.StringIncrementAsync(key);
            if(n == 1) await _db.KeyExpireAsync(key, ttl);
            return n;
        }

        private String CodeHash(String userId, VerificationPurpose purpose, String target, String code)
        {
            return Hmac($"{userId}|{purpose}|{target}|{code}");
        }
        private String Hmac(String s)
        {
            return Convert.ToHexString(HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(s)));
        }
    }
}
