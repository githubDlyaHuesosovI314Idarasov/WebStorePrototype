using Refit;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Services.API.Keycloak
{
    public interface IKeycloakPasswordAPI
    {
        [Post("/realms/{realm}/password/change-password")]
        Task<ApiResponse<KeycloakSpiResponse>> ChangePasswordAsync([AliasAs("realm")] String realm, [Body] ChangePasswordSpiRequest request, CancellationToken cancellationToken);
    }
}
