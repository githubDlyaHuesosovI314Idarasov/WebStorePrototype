using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Development-only gateway for the Fake mode: writes the message to the local outbox
    /// instead of sending it. Also used as the outbox leg of the Development Brevo combo.
    /// </summary>
    internal sealed class FakeEmailGateway(ILogger<FakeEmailGateway> logger) : IEmailGateway
    {
        public async Task SendAsync(String to, String subject, String body, CancellationToken ct)
        {
            await DevOutbox.WriteAsync("email", to, subject, body, ct);
            logger.LogInformation("Email written to the development outbox.");
        }
    }
}
