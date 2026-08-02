using DAL.Models;
using MassTransit.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserStoreController : ControllerBase
    {
        private IMediator _mediator;
        public UserStoreController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize]
        public Task<UserStore> GetUserStore()
        {
            
        }

    }
}
