using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Gateways
{
    /// <summary>
    /// Sends transactional email through a generic HTTP JSON API:
    /// POST { Email:Endpoint } with { from, to, subject, body }.
    /// </summary>
    internal sealed class HttpEmailGateway(IHttpClientFactory httpClientFactory, IOptions<EmailOptions> options) : IEmailGateway
    {
        public async Task SendAsync(String to, String subject, String body, CancellationToken ct)
        {
            var settings = options.Value;
            if (String.IsNullOrWhiteSpace(settings.Endpoint))
            {
                throw new InvalidOperationException("Email:Endpoint is not configured.");
            }

            using var client = httpClientFactory.CreateClient("email");
            using var request = new HttpRequestMessage(HttpMethod.Post, settings.Endpoint)
            {
                Content = JsonContent.Create(new EmailPayload(settings.From, to, subject, body))
            };

            if (!String.IsNullOrWhiteSpace(settings.ApiKey))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
            }

            using var response = await client.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
        }

        private sealed record EmailPayload(
            [property: JsonPropertyName("from")] String From,
            [property: JsonPropertyName("to")] String To,
            [property: JsonPropertyName("subject")] String Subject,
            [property: JsonPropertyName("body")] String Body);
    }
}
