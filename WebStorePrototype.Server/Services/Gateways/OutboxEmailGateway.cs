using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Development-only companion gateway: writes a copy of every email to the local
    /// outbox so the confirmation code stays readable without checking the real inbox.
    /// </summary>
    internal sealed class OutboxEmailGateway(ILogger<OutboxEmailGateway> logger) : IEmailGateway
    {
        public async Task SendAsync(String to, String subject, String body, CancellationToken ct)
        {
            await DevOutbox.WriteAsync("email", to, subject, body, ct);
            logger.LogInformation("Email copied to the development outbox.");
        }
    }
}
