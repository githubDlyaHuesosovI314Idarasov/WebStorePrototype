using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;

namespace WebStorePrototype.Server.Services.Base
{
    public interface IKeycloakUserService
    {
        Task<KeycloakUser?> GetUserAsync(String userId, CancellationToken ct = default);
        Task UpdateUserAsync(String userId, UpdateProfileRequest userUpdate, CancellationToken ct = default);
    }
}
