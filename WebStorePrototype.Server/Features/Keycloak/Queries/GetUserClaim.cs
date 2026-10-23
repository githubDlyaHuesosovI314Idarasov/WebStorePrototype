using MediatR;
using System.Security.Claims;


namespace WebStorePrototype.Server.Features.Keycloak.Queries
{
    public record GetUserClaims() : IRequest<IEnumerable<Claim>>;

    public class GetUserClaimHandler
    {
        private HttpContext _httpContext;
        public GetUserClaimHandler(HttpContext httpContext) 
        {
            _httpContext = httpContext;
        }


    } 
}
