namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public record ChangePhoneNumberRequest(String CurrentPhoneNumber, String NewPhoneNumber);
}
