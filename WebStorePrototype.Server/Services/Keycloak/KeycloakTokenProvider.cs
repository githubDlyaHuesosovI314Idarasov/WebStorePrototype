using MassTransit.Configuration;
using Microsoft.Extensions.Options;
using Refit;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.Request;
using WebStorePrototype.Server.Services.API.Keycloak;

namespace WebStorePrototype.Server.Services.Keycloak
{
    public class KeycloakTokenProvider
    {
        private readonly IKeycloakTokenAPI _api;
        private readonly KeycloakConfiguration _keycloakConfiguration;
        private readonly ILogger<KeycloakTokenProvider> _logger;
        private readonly SemaphoreSlim _lock = new(1, 1);
        private String? _token;
        private DateTime _tokenExpiresAt;

        public KeycloakTokenProvider(IKeycloakTokenAPI api, IOptions<KeycloakConfiguration> keycloakConfiguration,
            ILogger<KeycloakTokenProvider> logger)
        {
            _api = api;
            _keycloakConfiguration = keycloakConfiguration.Value;
            _logger = logger;
        }

        public async Task<String> GetTokenAsync(CancellationToken ct = default)
        {
            if (_token != null && DateTime.UtcNow < _tokenExpiresAt)
            {
                return _token;
            }

            await _lock.WaitAsync(ct);
            try
            {
                if (_token != null && DateTime.UtcNow < _tokenExpiresAt)
                {
                    return _token;
                }

                var tokenResponse = await _api.GetTokenAsync(_keycloakConfiguration.Realm, new TokenRequest
                {
                    ClientId = _keycloakConfiguration.ClientId,
                    ClientSecret = _keycloakConfiguration.ClientSecret,
                }, ct);

                _token = tokenResponse.AccessToken;
                _tokenExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn - 30);

                return _token!;
            }
            catch (ApiException ex)
            {
                // Never log the client secret or the response body.
                _logger.LogWarning("Keycloak token request failed. StatusCode: {StatusCode}, Realm: {Realm}",
                    (Int32)ex.StatusCode, _keycloakConfiguration.Realm);
                throw;
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}
