using MediatR;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record PutUserCommand(String userId, UpdateProfileRequest update) : IRequest;

    public class PutUserHandler : IRequestHandler<PutUserCommand>
    {
        private readonly IKeycloakUserService _service;
        public PutUserHandler(IKeycloakUserService service)
        {
            _service = service;
        }
        public async Task Handle(PutUserCommand request, CancellationToken cancellationToken)
        {
            await _service.UpdateUserAsync(request.userId, request.update, cancellationToken);
        }
    }
}
