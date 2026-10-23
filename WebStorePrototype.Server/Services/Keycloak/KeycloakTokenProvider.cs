using System.Text.Json;
using System.Net.Http.Json;
using MassTransit.Configuration;
using Microsoft.Extensions.Options;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Services.API.Keycloak;
using System.Runtime.InteropServices;
using WebStorePrototype.Server.Models.Keycloak.Request;

namespace WebStorePrototype.Server.Services.Keycloak
{
    public class KeycloakTokenProvider
    {
        private readonly IKeycloakTokenAPI _api;
        private readonly KeycloakConfiguration _keycloakConfiguration;
        private readonly SemaphoreSlim _lock = new (1,1);
        private String? _token;
        private DateTime _tokenExpiresAt;

        public KeycloakTokenProvider(IKeycloakTokenAPI api, IOptions<KeycloakConfiguration> keycloakConfiguration)
        {
            _api = api;
            _keycloakConfiguration = keycloakConfiguration.Value;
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
            finally
            {
                _lock.Release();
            }
        }



    }
}
