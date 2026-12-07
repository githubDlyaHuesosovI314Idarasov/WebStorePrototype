using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Development-only email gateway used when no HTTP provider is configured.
    /// </summary>
    internal sealed class FakeEmailGateway(ILogger<FakeEmailGateway> logger) : IEmailGateway
    {
        public async Task SendAsync(String to, String subject, String body, CancellationToken ct)
        {
            await DevOutbox.WriteAsync("email", to, subject, body, ct);
            logger.LogInformation("Email written to development outbox.");
        }
    }
}
