using Microsoft.Extensions.Options;
using System.Net;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Services.API.Keycloak;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Keycloak
{
    public class KeycloakUserService : IKeycloakUserService 
    {
        private readonly IKeycloakAdminAPI _api;
        private readonly String _realm;

        public KeycloakUserService(IKeycloakAdminAPI api, IOptions<KeycloakConfiguration> keycloakConfiguration)
        {
            _api = api;
            _realm = keycloakConfiguration.Value.Realm;
        }

        public async Task<KeycloakUser?> GetUserAsync(String userId, CancellationToken ct = default)
        {
            using var resp = await _api.GetUserAsync(_realm, userId, ct);
            if (resp.StatusCode == HttpStatusCode.NotFound) return null;
            await resp.EnsureSuccessStatusCodeAsync();

            return resp.Content;
        }

        public async Task UpdateUserAsync(String userId, UpdateProfileRequest request, CancellationToken ct = default)
        {
            using var putResp = await _api.UpdateUserAsync(_realm, userId, request, ct);
            if (putResp.StatusCode == HttpStatusCode.Conflict)
                throw new KeycloakEmailConflictException();
            if (!putResp.IsSuccessStatusCode)
                throw putResp.Error;
        }

        private class KeycloakEmailConflictException : Exception { }

    }
}
