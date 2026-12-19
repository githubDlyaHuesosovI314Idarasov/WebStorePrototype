using AutoMapper;
using DAL.EF;
using DAL.Repos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WebStorePrototype.Server.Models.DTO_s;
using WebStorePrototype.Server.Services;

namespace WebStorePrototype.Server.Features.FavoriteProduct.Queries
{
    public record GetFavoritesQuery() : IRequest<IReadOnlyList<FavoriteProductDTO>>;

    public class GetFavoritesQueryHandler : IRequestHandler<GetFavoritesQuery, IReadOnlyList<FavoriteProductDTO>>
    {
        private readonly WebStoreDBContext _context;
        private readonly IOwnerContext _ownerContext;
        private readonly IMapper _mapper;
        public GetFavoritesQueryHandler(WebStoreDBContext context, IOwnerContext ownerContext, IMapper mapper)
        {
            _context = context;
            _ownerContext = ownerContext;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<FavoriteProductDTO>> Handle(GetFavoritesQuery request, CancellationToken ct)
        {
            var ownerRef = _ownerContext.Current;

            if(!ownerRef.IsAuthenticated && ownerRef.AnonymousId == null)
            {
                return Array.Empty<FavoriteProductDTO>();
            }

            var query = ownerRef.IsAuthenticated ? 
                _context.FavoriteProducts.Where(x => x.UserId == ownerRef.UserId) : 
                _context.FavoriteProducts.Where(x => x.AnonymousId == ownerRef.AnonymousId);

            var items = await query.ToListAsync(ct);

            return items.Select(_mapper.Map<FavoriteProductDTO>).ToList();
        }
    }
}
