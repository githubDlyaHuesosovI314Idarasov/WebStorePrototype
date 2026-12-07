using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Sends SMS through the Twilio REST API without the Twilio SDK:
    /// POST /2010-04-01/Accounts/{AccountSid}/Messages.json with Basic auth.
    /// </summary>
    internal sealed class TwilioSmsGateway(
        IHttpClientFactory httpClientFactory,
        IOptions<SmsOptions> options,
        ILogger<TwilioSmsGateway> logger) : ISmsGateway
    {
        public async Task SendAsync(String to, String text, CancellationToken ct)
        {
            var settings = options.Value;
            if (String.IsNullOrWhiteSpace(settings.AccountSid) ||
                String.IsNullOrWhiteSpace(settings.AuthToken) ||
                String.IsNullOrWhiteSpace(settings.FromNumber))
            {
                throw new InvalidOperationException("Twilio is not configured (AccountSid, AuthToken, FromNumber).");
            }

            using var client = httpClientFactory.CreateClient("twilio");
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"2010-04-01/Accounts/{Uri.EscapeDataString(settings.AccountSid)}/Messages.json")
            {
                Content = new FormUrlEncodedContent(new Dictionary<String, String>
                {
                    ["To"] = to,
                    ["From"] = settings.FromNumber,
                    ["Body"] = text
                })
            };

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{settings.AccountSid}:{settings.AuthToken}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                // The response body may contain the recipient number, so only the status is logged.
                logger.LogWarning("Twilio rejected an SMS. StatusCode: {StatusCode}", (Int32)response.StatusCode);
                response.EnsureSuccessStatusCode();
            }

            logger.LogInformation("SMS handed to Twilio.");
        }
    }
}
