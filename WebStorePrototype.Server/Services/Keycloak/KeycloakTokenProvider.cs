using System.Text.Json;
using System.Net.Http.Json;
using MassTransit.Configuration;
using Microsoft.Extensions.Options;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Services.API.Keycloak;
using System.Runtime.InteropServices;
using WebStorePrototype.Server.Models.Keycloak.Request;
using MassTransit.SagaStateMachine;
using Refit;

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
            catch(ApiException ex)
            {
                Console.WriteLine($"{ex.HttpMethod} {ex.Uri} -> {(int)ex.StatusCode}");
                Console.WriteLine($"Realm='{_keycloakConfiguration.Realm}', ClientId='{_keycloakConfiguration.ClientId}', SecretEmpty={string.IsNullOrEmpty(_keycloakConfiguration.ClientSecret)}");
                Console.WriteLine(ex.Content);
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get token from Keycloak: {ex.Message}", ex);
            }
            finally
            {
                _lock.Release();
            }
            
        }



    }
}
