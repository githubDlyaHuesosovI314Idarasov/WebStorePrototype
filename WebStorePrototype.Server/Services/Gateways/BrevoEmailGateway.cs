using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Sends transactional email through the Brevo REST API without the Brevo SDK:
    /// POST /v3/smtp/email with an "api-key" header and a JSON payload.
    /// </summary>
    internal sealed class BrevoEmailGateway(
        IHttpClientFactory httpClientFactory,
        IOptions<EmailOptions> options,
        ILogger<BrevoEmailGateway> logger) : IEmailGateway
    {
        public async Task SendAsync(String to, String subject, String body, CancellationToken ct)
        {
            var settings = options.Value;
            if (String.IsNullOrWhiteSpace(settings.BrevoApiKey))
            {
                throw new InvalidOperationException("Email:BrevoApiKey is required for the Brevo gateway.");
            }

            var (fromName, fromAddress) = SplitFrom(settings.From, settings.FromName);
            if (String.IsNullOrWhiteSpace(fromAddress) || !fromAddress.Contains('@'))
            {
                throw new InvalidOperationException("Email:From must be an email address for the Brevo gateway.");
            }

            var baseUrl = String.IsNullOrWhiteSpace(settings.BrevoBaseUrl)
                ? "https://api.brevo.com"
                : settings.BrevoBaseUrl.TrimEnd('/');

            using var client = httpClientFactory.CreateClient("brevo");
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v3/smtp/email")
            {
                Content = JsonContent.Create(new BrevoPayload(
                    new BrevoSender(fromAddress, fromName),
                    new[] { new BrevoRecipient(to) },
                    subject,
                    body))
            };
            request.Headers.TryAddWithoutValidation("api-key", settings.BrevoApiKey);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                // Brevo error bodies can echo the recipient address, so only the status is logged.
                logger.LogWarning("Brevo rejected an email. StatusCode: {StatusCode}", (Int32)response.StatusCode);
                response.EnsureSuccessStatusCode();
            }

            logger.LogInformation("Email handed to Brevo. Subject: {Subject}", subject);
        }

        /// <summary>
        /// Accepts both "Name &lt;address@example.com&gt;" and a bare address with a separate
        /// display name, so the same Email:From value works for every gateway.
        /// </summary>
        private static (String? Name, String Address) SplitFrom(String from, String? fallbackName)
        {
            var value = from?.Trim() ?? String.Empty;
            var open = value.LastIndexOf('<');
            var close = value.LastIndexOf('>');
            if (open >= 0 && close > open)
            {
                var name = value[..open].Trim().Trim('"');
                return (String.IsNullOrWhiteSpace(name) ? fallbackName : name, value[(open + 1)..close].Trim());
            }

            return (fallbackName, value);
        }

        private sealed record BrevoPayload(
            [property: JsonPropertyName("sender")] BrevoSender Sender,
            [property: JsonPropertyName("to")] BrevoRecipient[] To,
            [property: JsonPropertyName("subject")] String Subject,
            [property: JsonPropertyName("textContent")] String TextContent);

        private sealed record BrevoSender(
            [property: JsonPropertyName("email")] String Email,
            [property: JsonPropertyName("name")]
            [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            String? Name);

        private sealed record BrevoRecipient(
            [property: JsonPropertyName("email")] String Email);
    }
}
