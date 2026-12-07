using Refit;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Services.Base
{
    public interface IKeycloakPhoneService
    {
        public Task<ApiResponse<KeycloakSpiResponse>> ChangePhoneNumberAsync(ChangePhoneNumberSpiRequest request, CancellationToken cancellationToken);
    }
}
