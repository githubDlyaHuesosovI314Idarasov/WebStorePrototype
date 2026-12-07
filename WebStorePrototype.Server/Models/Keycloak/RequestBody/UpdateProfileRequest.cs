namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public sealed record UpdateProfileRequest(String? FirstName, String? LastName, String? ThirdName, String? PhoneNumber);
}
