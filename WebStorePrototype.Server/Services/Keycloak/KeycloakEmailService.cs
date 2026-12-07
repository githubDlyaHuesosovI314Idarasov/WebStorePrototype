using MassTransit.Configuration;
using Microsoft.Extensions.Options;
using Refit;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;
using WebStorePrototype.Server.Services.API.Keycloak;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.Keycloak
{
    public class KeycloakEmailService : IKeycloakEmailService
    {
        private readonly IKeycloakEmailAPI _api;
        private readonly KeycloakConfiguration _options;
        public KeycloakEmailService(IKeycloakEmailAPI api, IOptions<KeycloakConfiguration> options)
        {
            _api = api;
            _options = options.Value;
        }
        public Task<ApiResponse<KeycloakSpiResponse>> ChangeEmailAsync(ChangeEmailSpiRequest emailRequest, CancellationToken ct = default)
        {
            return _api.ChangeEmailAsync(_options.Realm, emailRequest, ct);
        }
    }
}
