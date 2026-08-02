using DAL.Models;
using DAL.Repos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using WebStorePrototype.Server.Features.Base;
using WebStorePrototype.Server.Services;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IMediator _mediator; 

        public StockController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<Stock?> Get(Guid id)
        {
            var stock = await _mediator.Send(new GetByIdQuery<Stock>(id));
            return stock;
        }

        [HttpGet]
        public async Task<IEnumerable<Stock>> GetAll()
        {
            var stocks = await _mediator.Send(new GetAllQuery<Stock>());
            return stocks;

        }

        [HttpPost]
        public async Task Create(Stock stock)
        {
            await _mediator.Send(new CreateCommand<Stock>(stock));
        }

        [HttpPut]
        public async Task Update(Stock stock)
        {
            await _mediator.Send(new UpdateCommand<Stock>(stock));
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id)
        {
            await _mediator.Send(new DeleteCommand<Stock>(id));
        }

        [HttpGet("batch")]
        public async Task<IEnumerable<Stock>> Batch(List<Guid> ids)
        {
            var stocks = await _mediator.Send(new GetBatchQuery<Stock>(ids));
            return stocks;
        }
    }
}
