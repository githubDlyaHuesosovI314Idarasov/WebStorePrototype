using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Development-only SMS gateway. Writes the message to a local outbox file so the code
    /// can be read without exposing it through application logs.
    /// </summary>
    internal sealed class FakeSmsGateway(ILogger<FakeSmsGateway> logger) : ISmsGateway
    {
        public async Task SendAsync(String to, String text, CancellationToken ct)
        {
            await DevOutbox.WriteAsync("sms", to, "sms", text, ct);
            logger.LogInformation("SMS written to development outbox.");
        }
    }
}
