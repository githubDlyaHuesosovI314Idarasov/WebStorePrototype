using WebStorePrototype.Server.Models.Keycloak.RequestBody;

namespace WebStorePrototype.Server.Models.Keycloak
{
    public static class ChangeEmailRequestFactory
    {
        public static ChangeEmailSpiRequest Create(String userId, String currentEmail, String newEmail)
        {
            return new ChangeEmailSpiRequest(userId, currentEmail, newEmail);
        }
    }
}
