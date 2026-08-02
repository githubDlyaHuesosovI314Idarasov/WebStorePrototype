namespace WebStorePrototype.Server.Models.API.Keycloak.Data
{
    public class SocialLinkRepresentation
    {
        public String? SocialProvider { get; set; }
        public String? SocialUserId { get; set; }
        public String? SocialUsername { get; set; }
    }
}
