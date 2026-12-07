using Refit;
using System.Text.Json;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Models.API.Common
{
    internal static class SpiResult
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static async Task<Result> FromTask(ApiResponse<KeycloakSpiResponse> response, ILogger logger, String fallbackCode)
        {
            if (response.IsSuccessStatusCode)
            {
                return Result.Success();
            }

            var statusCode = response.StatusCode is { } status ? (Int32)status : 0;

            KeycloakSpiResponse? body = null;
            if (response.Error is ApiException ex && !String.IsNullOrWhiteSpace(ex.Content))
            {
                try
                {
                    body = JsonSerializer.Deserialize<KeycloakSpiResponse>(ex.Content, JsonOptions);
                }
                catch (JsonException)
                {
                    logger.LogWarning("Keycloak SPI returned a non-JSON error body. StatusCode: {StatusCode}", statusCode);
                }
            }

            logger.LogWarning("Keycloak SPI call failed. StatusCode: {StatusCode}, ErrorCode: {ErrorCode}",
                statusCode, body?.Code);

            return Result.Failure(new Error(body?.Code ?? fallbackCode, body?.Message ?? "Operation failed."));
        }
    }
}
