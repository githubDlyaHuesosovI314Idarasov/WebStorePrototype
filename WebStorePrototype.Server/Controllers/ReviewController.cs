using AutoMapper;
using Contracts;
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
    public class ReviewController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public ReviewController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet("{id:guid}")]
        public async Task<Review?> Get(Guid id)
        {
            var review = await _mediator.Send(new GetByIdQuery<Review>(id));
            return review;
        }

        [HttpGet]
        public async Task<IEnumerable<Review>> GetAll()
        {
            var reviews = await _mediator.Send(new GetAllQuery<Review>());
            return reviews;
        }

        [HttpPost]
        public async Task Create(Review review)
        {
            await _mediator.Send(new CreateCommand<Review>(review));
        }

        [HttpPut]
        public async Task Update(Review review)
        {
            await _mediator.Send(new UpdateCommand<Review>(review));
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id)
        {
            await _mediator.Send(new DeleteCommand<Review>(id));
        }

        [HttpGet("batch")]
        public async Task<IEnumerable<Review>> Batch(List<Guid> ids)
        {
            var reviews = await _mediator.Send(new GetBatchQuery<Review>(ids));
            return reviews;
        }

        [HttpPost("publish")]
        public async Task Publish(Review review)
        {
            var reviewNotify = _mapper.Map<ReviewNotify>(review);
            await _mediator.Publish(reviewNotify);
        }
    }
} 

