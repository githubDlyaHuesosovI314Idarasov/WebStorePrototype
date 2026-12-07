using Refit;
using System.Text.Json.Nodes;
using WebStorePrototype.Server.Models.API.Keycloak.Data;
using WebStorePrototype.Server.Models.API.Keycloak.QueryParams;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;

namespace WebStorePrototype.Server.Services.API.Keycloak
{
    public interface IKeycloakAdminAPI
    {
        [Get("/admin/realms/{realm}/users/{id}")]
        Task<ApiResponse<KeycloakUser>> GetUserAsync(String realm, String id, CancellationToken ct);

        [Put("/admin/realms/{realm}/users/{id}")]
        Task<IApiResponse> UpdateUserAsync(String realm, String id, [Body] UpdateProfileRequest userUpdate, CancellationToken ct);

        [Put("/admin/realms/{realm}/users/{id}/reset-password")]
        Task<IApiResponse> ResetPasswordAsync(String realm, String id, [Body] KeycloakCredential passwordRequest, CancellationToken ct);

        [Put("/admin/realms/{realm}/users/{id}")]
        Task<IApiResponse> UpdateEmailAsync(String realm, String id, [Body] ChangeEmailSpiRequest emailRequest, CancellationToken ct);
    }
}
