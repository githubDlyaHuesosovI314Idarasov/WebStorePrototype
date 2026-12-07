using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebStorePrototype.Server.Features.Keycloak.Commands;
using WebStorePrototype.Server.Features.Keycloak.Queries;
using WebStorePrototype.Server.Models.API.Keycloak;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Services.Keycloak;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : BaseApiController
    {
        private readonly IMediator _mediator;
        private String UserId => User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value ?? String.Empty;
        private readonly TimeSpan RequestWindow = TimeSpan.FromMinutes(5);
        private readonly TimeSpan ConfirmWindow = TimeSpan.FromMinutes(15);
        private String SessionId => User.FindFirst("sid")?.Value ?? String.Empty;
        private IActionResult? RequireRecentAuth(TimeSpan maxAge) => RecentAuth.IsFresh(User, maxAge) ? null : StatusCode(StatusCodes.Status403Forbidden, new {code = "REAUTH_REQUIRED", messasge = "Recent authentication required"});

        public ProfileController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("me")]
        public async Task<KeycloakUser?> GetProfile(CancellationToken cancellationToken)
        {
            return await _mediator.Send(new GetUserQuery(UserId), cancellationToken);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileRequest update, CancellationToken cancellationToken)
        {
            await _mediator.Send(new PutUserCommand(UserId, update), cancellationToken);
            return NoContent();
        }

        [HttpPut("password-reset")]
        [EnableRateLimiting("sensitive")]
        public async Task<IActionResult> ResetPassword(ChangePasswordRequest request, CancellationToken cancellationToken)
        {
            if(RequireRecentAuth(RequestWindow) is { } denied )
            {
                return denied;
            }
            var result = await _mediator.Send(new ChangePasswordCommand(UserId, SessionId, request.NewPassword), cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("email/request")]
        [EnableRateLimiting("sensitive")]
        public async Task<IActionResult> RequestEmailChange(RequestEmailChangeBody body, CancellationToken cancellationToken)
        {
            if (RequireRecentAuth(RequestWindow) is { } denied)
            {
                return denied;
            }
            var result = await _mediator.Send(new RequestEmailChangeCommand(UserId, body.NewEmail), cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("email/confirm")]
        [EnableRateLimiting("sensitive")]
        public async Task<IActionResult> ConfirmEmailChange(ConfirmCodeBody body, CancellationToken cancellationToken)
        {
            if (RequireRecentAuth(ConfirmWindow) is { } denied)
            {
                return denied;
            }
            var result = await _mediator.Send(new ConfirmEmailChangeCommand(UserId, body.Code), cancellationToken);
            return HandleResult(result);
        }


        [HttpPost("phone/request")]
        [EnableRateLimiting("sensitive")]
        public async Task<IActionResult> RequestPhoneChange(RequestPhoneNumberChangeBody body, CancellationToken cancellationToken)
        {
            if(RequireRecentAuth(RequestWindow) is { } denied)
            {
                return denied;
            }
            var result = await _mediator.Send(new RequestPhoneChangeCommand(UserId, body.NewPhoneNumber), cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("phone/confirm")]
        [EnableRateLimiting("sensitive")]
        public async Task<IActionResult> ConfirmPhoneChange(ConfirmCodeBody body, CancellationToken cancellationToken)
        {
            if (RequireRecentAuth(ConfirmWindow) is { } denied)
            {
                return denied;
            }
            var result = await _mediator.Send(new ConfirmPhoneChangeCommand(UserId, body.Code), cancellationToken);
            return HandleResult(result);
        }
    }
}
