using DAL.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebStorePrototype.Server.Features.FavoriteProduct.Commands;
using WebStorePrototype.Server.Features.FavoriteProduct.Queries;
using WebStorePrototype.Server.Models.DTO_s;

namespace WebStorePrototype.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoriteProductsController : Controller
    {
        private readonly IMediator _mediator;

        public FavoriteProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<FavoriteProductDTO> GetFavoriteProduct(Guid id)
        {
            return await _mediator.Send(new GetFavoriteProductQuery(id));
        }

        [HttpPost("{productId:guid}")]
        public async Task AddFavoriteProduct(Guid productId, String? userId)
        {
            await _mediator.Send(new AddFavoriteProductCommand(productId, userId));
        }

        [HttpDelete("{id:guid}")]
        public async Task RemoveFavoriteProduct(Guid id)
        {
            await _mediator.Send(new RemoveFavoriteProductCommand(id));
        }

        [HttpPut]
        public async Task UpdateFavoriteProduct([FromBody] FavoriteProduct product)
        {
            await _mediator.Send(new UpdateFavoriteProductCommand(product));
        }
    }

}

