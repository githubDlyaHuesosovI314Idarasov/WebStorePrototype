using DAL.EF;
using DAL.Models;
using DAL.Repos;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;

namespace WebStorePrototype.Server.Features.UserStoreController.Queries
{
    public record GetUserStoreQuery() : IRequest<UserStore>;

    public class GetUserStoreQueryHandler  //: IRequestHandler<GetUserStoreQuery, UserStore>
    {
        private Repo<UserStore> _repo;
        public GetUserStoreQueryHandler(WebStoreDBContext dbContext, HybridCache cache) 
        {
            _repo = new Repo<UserStore>(dbContext, cache);
        }
        

    }
}
