using WebStorePrototype.Server.Models.Keycloak.RequestBody;

namespace WebStorePrototype.Server.Models.Keycloak
{
    public static class ChangePasswordRequestFactory
    {
        public static ChangePasswordSpiRequest Create(String userId, String currentPassword, String newPassword)
        {
            return new ChangePasswordSpiRequest(userId, currentPassword, newPassword);
        }
    }
}
