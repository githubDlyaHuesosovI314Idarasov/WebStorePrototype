namespace WebStorePrototype.Server.Models.DTO_s.Keycloak
{
    public class LoginUserDTO
    {
        public String? UserName { get; set; }
        public String? Email { get; set; }
        public String Password { get; set; } = null!;
    }
}
