using DAL.Models;
using DAL.Repos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using WebStorePrototype.Server.Features.Base;
using WebStorePrototype.Server.Services;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductImageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<ProductImage?> Get(Guid id)
        {
            var productImage = await _mediator.Send(new GetByIdQuery<ProductImage>(id));
            return productImage;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductImage>> GetAll()
        {
            var productImages = await _mediator.Send(new GetAllQuery<ProductImage>());
            return productImages;
        }

        [HttpPost]
        public async Task Create(ProductImage productImage)
        {
            await _mediator.Send(new CreateCommand<ProductImage>(productImage));
        }

        [HttpPut]
        public async Task Update(ProductImage productImage)
        {
            await _mediator.Send(new UpdateCommand<ProductImage>(productImage));
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id)
        {
            await _mediator.Send(new DeleteCommand<ProductImage>(id));
        }

        [HttpGet("batch")]
        public async Task<IEnumerable<ProductImage>> Batch(List<Guid> ids)
        {
            var productImages = await _mediator.Send(new GetBatchQuery<ProductImage>(ids));
            return productImages;
        }

    }
}
