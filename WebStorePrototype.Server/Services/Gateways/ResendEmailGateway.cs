using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Sends transactional email through the Resend REST API without the Resend SDK:
    /// POST /emails with a Bearer API key and a JSON payload.
    /// </summary>
    internal sealed class ResendEmailGateway(
        IHttpClientFactory httpClientFactory,
        IOptions<EmailOptions> options,
        ILogger<ResendEmailGateway> logger) : IEmailGateway
    {
        public async Task SendAsync(String to, String subject, String body, CancellationToken ct)
        {
            var settings = options.Value;
            if (String.IsNullOrWhiteSpace(settings.ResendApiKey))
            {
                throw new InvalidOperationException("Email:ResendApiKey is required for the Resend gateway.");
            }

            if (String.IsNullOrWhiteSpace(settings.From))
            {
                throw new InvalidOperationException("Email:From is required for the Resend gateway.");
            }

            var baseUrl = String.IsNullOrWhiteSpace(settings.ResendBaseUrl)
                ? "https://api.resend.com"
                : settings.ResendBaseUrl.TrimEnd('/');

            using var client = httpClientFactory.CreateClient("resend");
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/emails")
            {
                Content = JsonContent.Create(new ResendPayload(settings.From, new[] { to }, subject, body))
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ResendApiKey);

            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                // Resend error bodies can echo the recipient address, so only the status is logged.
                logger.LogWarning("Resend rejected an email. StatusCode: {StatusCode}", (Int32)response.StatusCode);
                response.EnsureSuccessStatusCode();
            }

            logger.LogInformation("Email handed to Resend. Subject: {Subject}", subject);
        }

        private sealed record ResendPayload(
            [property: JsonPropertyName("from")] String From,
            [property: JsonPropertyName("to")] String[] To,
            [property: JsonPropertyName("subject")] String Subject,
            [property: JsonPropertyName("text")] String Text);
    }
}
