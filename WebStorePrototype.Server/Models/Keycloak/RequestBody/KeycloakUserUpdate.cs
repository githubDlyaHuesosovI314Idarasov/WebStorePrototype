namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public record KeycloakUserUpdate(String Email, String Password, String FirstName, String LastName, String ThirdName, String PhoneNumber);
}
