namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public record ChangeEmailSpiRequest(String UserId, String NewEmail);
}
