using DAL.Models;
using DAL.Repos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebStorePrototype.Server.Features.Base;
using WebStorePrototype.Server.Features.FavoriteProduct.Commands;
using WebStorePrototype.Server.Features.ViewedProduct.Commands;
using WebStorePrototype.Server.Features.ViewedProduct.Queries;
using WebStorePrototype.Server.Models.DTO_s;
using WebStorePrototype.Server.Services;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ViewedProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ViewedProductsController(IMediator mediator) 
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<ViewedProductDTO> GetViewedProductsAsync([FromQuery] Guid id) {
            return await _mediator.Send(new GetViewedProductsQuery(id));
        }

        [HttpPost("{productId:guid}")]
        public async Task AddViewedProductProducts(Guid productId, [FromQuery] String? userId) 
        {
            await _mediator.Send(new AddViewedProductCommand(productId, userId));
        }

        [HttpDelete("{id:guid}")]
        public async Task RemoveFavoriteProduct(Guid id)
        {
            await _mediator.Send(new RemoveViewedProductCommand(id));
        }

        [HttpPut]
        public async Task UpdateFavoriteProduct(FavoriteProduct product)
        {
            await _mediator.Send(new UpdateFavoriteProductCommand(product));
        }

        [HttpGet("batch")]
        public async Task<IEnumerable<ViewedProduct>> Batch(List<Guid> ids)
        {
            var viewedProducts = await _mediator.Send(new GetBatchQuery<ViewedProduct>(ids));
            return viewedProducts;
        }



    }
}
