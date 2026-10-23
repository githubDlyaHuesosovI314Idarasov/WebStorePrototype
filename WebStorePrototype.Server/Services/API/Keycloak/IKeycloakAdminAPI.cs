using Refit;
using System.Text.Json.Nodes;
using WebStorePrototype.Server.Models;

namespace WebStorePrototype.Server.Services.API.Keycloak
{
    public interface IKeycloakAdminAPI
    {
        [Get("/admin/realms/{realm}/users/{id}")]
        Task<ApiResponse<JsonNode>> GetUserAsync(String realm, String id, CancellationToken ct);

        [Put("/admin/realms/{realm}/users/{id}")]
        Task<IApiResponse> UpdateUserAsync(String realm, String id, [Body] JsonNode user, CancellationToken ct);
    }
}
