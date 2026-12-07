using Refit;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Services.Base
{
    public interface IKeycloakPasswordService
    {
        Task<ApiResponse<KeycloakSpiResponse>> ChangePasswordAsync(ChangePasswordSpiRequest request, CancellationToken ct = default);
    }
}
