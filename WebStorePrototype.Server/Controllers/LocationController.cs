using AutoMapper;
using DAL.Models;
using DAL.Repos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebStorePrototype.Server.Features.Base;


namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LocationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<Location?> Get(Guid id)
        {
            var location = await _mediator.Send(new GetByIdQuery<Location>(id));
            return location;
        }

        [HttpGet]
        public async Task<IEnumerable<Location>> GetAll()
        {
            var locations = await _mediator.Send(new GetAllQuery<Location>());
            return locations;
        }

        [HttpPost]
        public async Task Create(Location location)
        {
            await _mediator.Send(new CreateCommand<Location>(location));
        }

        [HttpPut]
        public async Task Update(Location location)
        {
            var updatedLocation = await _mediator.Send(new UpdateCommand<Location>(location));
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id)
        {
            await _mediator.Send(new DeleteCommand<Location>(id));

        }

        [HttpGet("batch")]
        public async Task<IEnumerable<Location>> Batch(List<Guid> ids)
        {
            var locations = await _mediator.Send(new GetBatchQuery<Location>(ids));
            return locations;
        }

    }
}
