using System.Text;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Development-only outbox. Messages (including verification codes) are written to a
    /// file outside the repository instead of application logs.
    /// </summary>
    internal static class DevOutbox
    {
        private static readonly SemaphoreSlim Gate = new(1, 1);

        public static async Task WriteAsync(String channel, String to, String subject, String body, CancellationToken ct)
        {
            var directory = Path.Combine(Path.GetTempPath(), "webstore-dev-outbox");
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, $"{channel}.log");

            var entry = new StringBuilder()
                .Append(DateTimeOffset.UtcNow.ToString("O"))
                .Append(" to=").Append(to)
                .Append(" subject=").Append(subject)
                .AppendLine()
                .AppendLine(body)
                .AppendLine("---")
                .ToString();

            await Gate.WaitAsync(ct);
            try
            {
                await File.AppendAllTextAsync(path, entry, Encoding.UTF8, ct);
            }
            finally
            {
                Gate.Release();
            }
        }
    }
}
