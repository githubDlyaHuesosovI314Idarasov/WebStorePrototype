using Microsoft.Extensions.Options;
using Refit;
using System.Net;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;
using WebStorePrototype.Server.Services.API.Keycloak;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Keycloak
{
    public class KeycloakPasswordService : IKeycloakPasswordService
    {
        private readonly IKeycloakPasswordAPI _passwordApi;
        private readonly KeycloakConfiguration _options;
        public KeycloakPasswordService(IKeycloakPasswordAPI passwordApi, IOptions<KeycloakConfiguration> options)
        {
            _passwordApi = passwordApi;
            _options = options.Value;
        }
        public Task<ApiResponse<KeycloakSpiResponse>> ChangePasswordAsync(ChangePasswordSpiRequest request, CancellationToken ct = default)
        {
            return _passwordApi.ChangePasswordAsync(_options.Realm, request, ct);
        }
    }
}
