using Keycloak.AuthServices.Authorization.Requirements;
using Refit;

namespace WebStorePrototype.Server.Services.API.Keycloak
{
    public interface IKeycloakAPIService
    {
        [Post("/admin/realms/{realm}/users")]
        public Task PostUser(String realm, [Body]);
    }
}
