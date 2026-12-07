using Refit;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Services.API.Keycloak
{
    public interface IKeycloakPhoneAPI
    {
        [Post("/realms/{realm}/phone-number/change-phone-number")]
        Task<ApiResponse<KeycloakSpiResponse>> ChangePhoneNumberAsync([AliasAs("realm")] String realm, [Body] ChangePhoneNumberSpiRequest request, CancellationToken cancellationToken);
    }
}
