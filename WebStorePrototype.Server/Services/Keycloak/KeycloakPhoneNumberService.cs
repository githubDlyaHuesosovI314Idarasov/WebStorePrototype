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
    public class KeycloakPhoneNumberService : IKeycloakPhoneService
    {
        public IKeycloakPhoneAPI _api;
        public KeycloakConfiguration _options;
        public KeycloakPhoneNumberService(IKeycloakPhoneAPI api, IOptions<KeycloakConfiguration> options)
        {
            _api = api;
            _options = options.Value;
        }
        public Task<ApiResponse<KeycloakSpiResponse>> ChangePhoneNumberAsync(ChangePhoneNumberSpiRequest request, CancellationToken cancellationToken)
        {
            return _api.ChangePhoneNumberAsync(_options.Realm, request, cancellationToken);
        }
    }
}
