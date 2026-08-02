using MediatR;
using System.Security.Claims;


namespace WebStorePrototype.Server.Features.Keycloak.Queries
{
    public record GetUserClaims() : IRequest<IEnumerable<Claim>>;

    public class GetUserClaimHandler : IRequestHandler<GetUserClaims, IEnumerable<Claim>>
    {
        private HttpContext _httpContext;
        public GetUserClaimHandler(HttpContext httpContext) 
        {
            _httpContext = httpContext;
        }

        public Task<IEnumerable<Claim>> Handle(GetUserClaims request, CancellationToken cancellationToken)
        {

            return _httpContext.User.Claims;
        }
    } 
}
