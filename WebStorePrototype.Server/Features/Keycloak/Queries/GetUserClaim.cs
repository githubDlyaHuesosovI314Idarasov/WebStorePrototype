using MediatR;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Services.Base;


namespace WebStorePrototype.Server.Features.Keycloak.Queries
{
    public record GetUserQuery(String userId) : IRequest<KeycloakUser?>;

    public class GetUserHandler : IRequestHandler<GetUserQuery, KeycloakUser?>
    {
        private readonly IKeycloakUserService _service;
        public GetUserHandler(IKeycloakUserService service) 
        {
            _service = service;
        }

        public async Task<KeycloakUser?> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetUserAsync(request.userId, cancellationToken);
        }
    } 
}
