using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Development-only combination: every message is written to the local outbox first,
    /// then handed to Twilio. If Twilio fails, the code is still available in the outbox
    /// and the failure is only logged, so local testing is not blocked.
    /// </summary>
    internal sealed class CompositeSmsGateway(
        TwilioSmsGateway real,
        FakeSmsGateway outbox,
        ILogger<CompositeSmsGateway> logger) : ISmsGateway
    {
        public async Task SendAsync(String to, String text, CancellationToken ct)
        {
            await outbox.SendAsync(to, text, ct);

            try
            {
                await real.SendAsync(to, text, ct);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                logger.LogError(ex, "Twilio delivery failed; the message remains in the development outbox.");
            }
        }
    }
}
