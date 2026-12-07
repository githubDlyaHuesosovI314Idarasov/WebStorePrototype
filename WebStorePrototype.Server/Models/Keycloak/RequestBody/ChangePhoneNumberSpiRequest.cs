namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public record ChangePhoneNumberSpiRequest(String UserId, String NewPhoneNumber);
}
