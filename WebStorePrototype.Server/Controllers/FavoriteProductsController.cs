using DAL.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebStorePrototype.Server.Features.FavoriteProduct.Commands;
using WebStorePrototype.Server.Features.FavoriteProduct.Queries;
using WebStorePrototype.Server.Models.DTO_s;

namespace WebStorePrototype.Server.Controllers
{
    [ApiController]
    [Route("api/favorites")]
    public class FavoriteProductsController : Controller
    {
        private readonly IMediator _mediator;

        public FavoriteProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IReadOnlyList<FavoriteProductDTO>> GetAll(CancellationToken ct)
        {
            return await _mediator.Send(new GetFavoritesQuery(), ct);
        }

        [HttpGet("{id:guid}")]
        public async Task<FavoriteProductDTO> GetFavoriteProduct(Guid id)
        {
            return await _mediator.Send(new GetFavoriteProductQuery(id));
        }

        [HttpPost("{productId:guid}")]
        public async Task AddFavoriteProduct(Guid productId, CancellationToken ct)
        {
            await _mediator.Send(new AddFavoriteProductCommand(productId), ct);
        }

        [HttpDelete("{id:guid}")]
        public async Task RemoveFavoriteProduct(Guid id, CancellationToken ct)
        {
            await _mediator.Send(new RemoveFavoriteProductCommand(id), ct);
        }

        [HttpPut]
        public async Task UpdateFavoriteProduct([FromBody] FavoriteProduct product, CancellationToken ct)
        {
            await _mediator.Send(new UpdateFavoriteProductCommand(product), ct);
        }
    }

}

