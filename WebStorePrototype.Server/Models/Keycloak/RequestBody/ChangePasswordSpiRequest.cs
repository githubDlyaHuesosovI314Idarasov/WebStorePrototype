namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public record ChangePasswordSpiRequest(String UserId, String NewPassword, String SessionId);
}
