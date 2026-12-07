namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public class KeycloakPasswordReset
    {
        public String Value { get; set; } = null!;
        public String? Type { get; set; } = "password";
        public Boolean? Temporary { get; set; } = false;
    }
}
