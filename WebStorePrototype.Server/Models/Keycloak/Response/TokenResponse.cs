using Refit;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.Keycloak.Response
{
    public record TokenResponse(
        [property: JsonPropertyName("access_token")] String AccessToken,
        [property: JsonPropertyName("expires_in")] Int32 ExpiresIn
        );
}
