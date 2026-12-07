using WebStorePrototype.Server.Models.Keycloak.RequestBody;

namespace WebStorePrototype.Server.Models.Keycloak
{
    public static class ChangePhoneNumberRequestFactory
    {
        public static ChangePhoneNumberSpiRequest Create(String userId, String newPhoneNumber)
        {
            return new ChangePhoneNumberSpiRequest(userId, newPhoneNumber);
        }
    }
}
