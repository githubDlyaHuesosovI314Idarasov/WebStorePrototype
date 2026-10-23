using Keycloak.AuthServices.Authorization.Requirements;
using Refit;
using WebStorePrototype.Server.Models.Keycloak.Request;
using WebStorePrototype.Server.Models.Keycloak.Response;

namespace WebStorePrototype.Server.Services.API.Keycloak
{
    public interface IKeycloakTokenAPI
    {
        [Post("/realms/{realm}/protocol/openid-connect/token")]
        Task<TokenResponse> GetTokenAsync(String realm, [Body(BodySerializationMethod.UrlEncoded)] TokenRequest body, CancellationToken cancellationToken);
    }
}
