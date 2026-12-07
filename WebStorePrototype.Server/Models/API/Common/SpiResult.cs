using Refit;
using System.Text.Json;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Models.API.Common
{
    internal static class SpiResult
    {
        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static async Task<Result> FromTask(ApiResponse<KeycloakSpiResponse> response, ILogger logger, String fallbackCode)
        {
            if (response.IsSuccessStatusCode)
            {
                return Result.Success();
            }

            KeycloakSpiResponse? body = null;
            if (response.Error is ApiException ex && !String.IsNullOrWhiteSpace(ex.Content))
            {
                try
                {
                    body = JsonSerializer.Deserialize<KeycloakSpiResponse>(ex.Content, jsonOptions);
                }
                catch(JsonException jsonException)
                {
                    Console.WriteLine($"Message: {jsonException.Message}");
                }
            }

            logger.LogWarning($"Keycloak SPI call failed. StatusCode: {(Int32) response.StatusCode!}, ErrorCode {body?.Code}");
            return Result.Failure(new Error(body?.Code ?? fallbackCode, body?.Message ?? "Operation failed."));
        }

    }
}
