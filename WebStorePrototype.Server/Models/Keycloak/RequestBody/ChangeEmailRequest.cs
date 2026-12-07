namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public record ChangeEmailRequest(String CurrentEmail, String NewEmail);
}
