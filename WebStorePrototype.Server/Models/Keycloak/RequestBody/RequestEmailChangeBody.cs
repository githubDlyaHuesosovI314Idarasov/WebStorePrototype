using System.ComponentModel.DataAnnotations;

namespace WebStorePrototype.Server.Models.Keycloak.RequestBody
{
    public sealed record RequestEmailChangeBody(String NewEmail);
}
