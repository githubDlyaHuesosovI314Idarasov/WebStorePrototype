using DAL.Models;
using DAL.Repos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using WebStorePrototype.Server.Features.Base;
using WebStorePrototype.Server.Features.CrudHandlers;
using WebStorePrototype.Server.Services;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<Category?> GetAsync(Guid id)
        {
            var category = await _mediator.Send(new GetByIdQuery<Category>(id));
            return category;
        }

        [HttpGet]
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var categories = await _mediator.Send(new GetAllQuery<Category>());
            return categories;
        }

        [HttpPost]
        public async Task Create(Category category)
        {
            await _mediator.Send(new CreateCommand<Category>(category));
        }

        [HttpPut]
        public async Task Update(Category category)
        {
            await _mediator.Send(new UpdateCommand<Category>(category));
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id)
        {
            await _mediator.Send(new DeleteCommand<Category>(id));
        }

        [HttpGet("batch")]
        public async Task<IEnumerable<Category>> Batch(List<Guid> ids)
        {
            var categories = await _mediator.Send(new GetBatchQuery<Category>(ids));
            return categories;
        }
    }
}
