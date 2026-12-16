using WebStorePrototype.Server.Models.Keycloak.RequestBody;

namespace WebStorePrototype.Server.Models.Keycloak
{
    public static class ChangeEmailRequestFactory
    {
        public static ChangeEmailSpiRequest Create(String userId, String newEmail)
        {
            return new ChangeEmailSpiRequest(userId, newEmail);
        }
    }
}
