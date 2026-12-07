using Microsoft.Extensions.Primitives;

namespace WebStorePrototype.Server.Models.Keycloak
{
    public class KeycloakConfiguration 
    {
        public String BaseUrl { get; set; } = null!;
        public String Realm { get; set; } = null!;
        public String ClientId { get; set; } = null!;
        public String ClientSecret { get; set; } = null!;
        public String MetadataAddress { get; set; } = null!;
        public String Issuer { get; set; } = null!;
        public String Authority { get; set; } = null!;
        public String Audience { get; set; } = null!;

    }
}
