using System.Net.Http.Headers;
using WebStorePrototype.Server.Services.Keycloak;

namespace WebStorePrototype.Server.Services.Handlers
{
    public class KeycloakAuthHandler : DelegatingHandler
    {
        private readonly KeycloakTokenProvider _tokenProvider;
        public KeycloakAuthHandler(KeycloakTokenProvider tokenProvider)
        {
            _tokenProvider = tokenProvider;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var token = await _tokenProvider.GetTokenAsync(ct);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await base.SendAsync(request, ct);
        }
    }
}
