namespace WebStorePrototype.Server.Models.Keycloak
{
    public class KeycloakUser
    {
        public String Username { get; set; } = null!;
        public String? Email { get; set; }
        public String? FirstName { get; set; }
        public String? SecondName { get; set; }
        public String? ThirdName { get; set; }
        public String? PhoneNumber { get; set; }
    }
}
