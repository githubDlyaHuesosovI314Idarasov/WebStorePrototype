using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebStorePrototype.Server.Features.Keycloak.Commands;
using WebStorePrototype.Server.Features.Keycloak.Queries;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Models.API.Keycloak;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : BaseApiController
    {
        private readonly IMediator _mediator;
        private String UserId => User.FindFirst("sub")?.Value ?? String.Empty;
        private String SessionId => User.FindFirst("sid")?.Value ?? String.Empty;
        private static readonly TimeSpan RequestWindow = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan ConfirmWindow = TimeSpan.FromMinutes(15);

        public ProfileController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("me")]
        [ProducesResponseType(typeof(KeycloakUser), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<KeycloakUser?> GetProfile(CancellationToken cancellationToken)
        {
            return await _mediator.Send(new GetUserQuery(UserId), cancellationToken);
        }

        [HttpPut("me")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateProfile(UpdateProfileRequest update, CancellationToken cancellationToken)
        {
            await _mediator.Send(new PutUserCommand(UserId, update), cancellationToken);
            return NoContent();
        }

        [HttpPut("password-reset")]
        [EnableRateLimiting("sensitive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ResetPassword(ChangePasswordRequest request, CancellationToken cancellationToken)
        {
            if (RequireRecentAuth(RequestWindow) is { } denied)
            {
                return denied;
            }

            var result = await _mediator.Send(new ChangePasswordCommand(UserId, SessionId, request.NewPassword), cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("email/request")]
        [EnableRateLimiting("sensitive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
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
        [EnableRateLimiting("phone-request")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> RequestPhoneChange(RequestPhoneNumberChangeBody body, CancellationToken cancellationToken)
        {
            if (RequireRecentAuth(RequestWindow) is { } denied)
            {
                return denied;
            }

            var result = await _mediator.Send(new RequestPhoneChangeCommand(UserId, body.NewPhoneNumber), cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("phone/confirm")]
        [EnableRateLimiting("phone-confirm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ConfirmPhoneChange(ConfirmCodeBody body, CancellationToken cancellationToken)
        {
            if (RequireRecentAuth(ConfirmWindow) is { } denied)
            {
                return denied;
            }

            var result = await _mediator.Send(new ConfirmPhoneChangeCommand(UserId, body.Code), cancellationToken);
            return HandleResult(result);
        }

        private IActionResult? RequireRecentAuth(TimeSpan maxAge)
            => RecentAuth.IsFresh(User, maxAge)
                ? null
                : HandleResult(Result.Failure(new Error("REAUTH_REQUIRED", "Recent authentication required.")));
    }
}
