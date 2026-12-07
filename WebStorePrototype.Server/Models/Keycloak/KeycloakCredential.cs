using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.Keycloak
{
    public record KeycloakCredential(
        [property: JsonPropertyName("value")] String Value,
        [property: JsonPropertyName("type")] String Type,
        [property: JsonPropertyName("temporary")] Boolean Temporary = false
        );
}
