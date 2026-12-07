using Refit;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Services.API.Keycloak
{
    public interface IKeycloakEmailAPI
    {
        [Post("/realms/{realm}/email/change-email")]
        Task<ApiResponse<KeycloakSpiResponse>> ChangeEmailAsync([AliasAs("realm")] String realm, [Body] ChangeEmailSpiRequest request, CancellationToken cancellationToken);
    }
}
