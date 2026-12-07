using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Development-only combination: every email is written to the local outbox first,
    /// then sent through the configured HTTP provider. Delivery failures are logged but
    /// do not hide the message from the local outbox.
    /// </summary>
    internal sealed class CompositeEmailGateway(
        HttpEmailGateway real,
        FakeEmailGateway outbox,
        ILogger<CompositeEmailGateway> logger) : IEmailGateway
    {
        public async Task SendAsync(String to, String subject, String body, CancellationToken ct)
        {
            await outbox.SendAsync(to, subject, body, ct);

            try
            {
                await real.SendAsync(to, subject, body, ct);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
            {
                logger.LogError(ex, "HTTP email delivery failed; the message remains in the development outbox.");
            }
        }
    }
}
