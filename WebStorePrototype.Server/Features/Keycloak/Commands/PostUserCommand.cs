using MediatR;
using Refit;
using WebStorePrototype.Server.Models.API.Keycloak.QueryParams;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record PostUserCommand(String realm, [Body] UserRepresentation UserRepresentation) : IRequest;
}
