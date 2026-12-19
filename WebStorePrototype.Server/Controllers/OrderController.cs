using AutoMapper;
using Contracts;
using DAL.Models;
using DAL.Repos;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using WebStorePrototype.Server.Features.Base;
using WebStorePrototype.Server.Features.CrudHandlers;
using WebStorePrototype.Server.Services;
using Order = DAL.Models.Order;

namespace WebStorePrototype.Server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public OrderController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet("{id:guid}")]
        public async Task<Order?> Get(Guid id)
        {
            var order = await _mediator.Send(new GetByIdQuery<Order>(id));
            return order;
        }

        [HttpGet]
        public async Task<IEnumerable<Order>> GetAll()
        {
            var orders = await _mediator.Send(new GetAllQuery<Order>());
            return orders;
        }

        [HttpPost]
        public async Task Create(Order order)
        {
            await _mediator.Send(new CreateCommand<Order>(order));
        }

        [HttpPut]
        public async Task Update(Order order)
        {
            await _mediator.Send(new UpdateCommand<Order>(order));
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id)
        {
            await _mediator.Send(new DeleteCommand<Order>(id));
        }

        [HttpGet("batch")]
        public async Task<IEnumerable<Order>> Batch(List<Guid> ids)
        {
            var orders = await _mediator.Send(new GetBatchQuery<Order>(ids));
            return orders;
        }

        [HttpPost("publish")]
        public async Task Publish(Order order)
        {
            var createdOrder = _mapper.Map<OrderCreated>(order);
            await _mediator.Send(new PublishCommand<OrderCreated>(createdOrder));
        }
    }
}
