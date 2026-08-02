using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebStorePrototype.Server.Features.LiqPay.Commands;
using WebStorePrototype.Server.Models;
using WebStorePrototype.Server.Models.LiqPay_API;
using WebStorePrototype.Server.Models.LiqPay_API.Request;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PaymentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("payWidget")]
        public async Task<IActionResult> PayWidget([FromBody] PayWidgetData acquiringData)
        {        
            var response = await _mediator.Send(new PostPayWidgetCommand(acquiringData));
            return Ok(response);

        }

        [HttpPost("refund")]
        public async Task<IActionResult> Refund([FromBody] RefundData refundData)
        {
            var response = await _mediator.Send(new RefundCommand(refundData));
            return Ok(response);
        }

    }
}
