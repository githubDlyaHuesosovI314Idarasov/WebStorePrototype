using Refit;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Services.Base
{
    public interface IKeycloakEmailService
    {
        Task<ApiResponse<KeycloakSpiResponse>> ChangeEmailAsync(ChangeEmailSpiRequest emailRequest, CancellationToken ct = default);
    }
}
