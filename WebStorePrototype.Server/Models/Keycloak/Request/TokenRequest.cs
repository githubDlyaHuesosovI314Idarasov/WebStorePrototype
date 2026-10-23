using Refit;

namespace WebStorePrototype.Server.Models.Keycloak.Request
{
    public class TokenRequest
    {
        [AliasAs("grant_type")]
        public String GrantType { get; set; } = "client_credentials";

        [AliasAs("client_id")]
        public String ClientId { get; set; } = default!;

        [AliasAs("client_secret")]
        public String ClientSecret { get; set; } = default!;
    }
}
