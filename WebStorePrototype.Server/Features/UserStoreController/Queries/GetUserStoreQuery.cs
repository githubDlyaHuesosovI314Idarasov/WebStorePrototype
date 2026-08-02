using DAL.EF;
using DAL.Models;
using DAL.Repos;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;

namespace WebStorePrototype.Server.Features.UserStoreController.Queries
{
    public record GetUserStoreQuery() : IRequest<UserStore>;

    public class GetUserStoreQuery : IRequestHandler<GetUserStoreQuery, UserStore>
    {
        private Repo<UserStore> _repo;
        public GetUserStoreQuery(WebStoreDBContext dbContext, HybridCache cache) 
        {
            _repo = new Repo<UserStore>(dbContext, cache);
        }

        public Task<UserStore> Handle(GetUserStoreQuery request, CancellationToken cancellationToken)
        {
            return _repo.GetAsync(request, cancellationToken);
        }
    }
}
