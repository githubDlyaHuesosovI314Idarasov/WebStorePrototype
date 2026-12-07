using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebStorePrototype.Server.Models.API.Common;

namespace WebStorePrototype.Server.Controllers
{
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess)
            {
                return Ok();
            }

            var code = result.Error?.Code ?? "UNKNOWN";
            var statusCode = code switch
            {
                "REAUTH_REQUIRED" => StatusCodes.Status403Forbidden,
                "USER_UNAVAILABLE" => StatusCodes.Status404NotFound,
                "DAILY_LIMIT_EXCEEDED" => StatusCodes.Status429TooManyRequests,
                _ when code.StartsWith("TOO_MANY_", StringComparison.Ordinal) => StatusCodes.Status429TooManyRequests,
                _ when code.EndsWith("_IN_USE", StringComparison.Ordinal) => StatusCodes.Status409Conflict,
                "EMAIL_ALREADY_EXISTS" => StatusCodes.Status409Conflict,
                _ when code.StartsWith("INVALID_", StringComparison.Ordinal) => StatusCodes.Status400BadRequest,
                _ when code.StartsWith("SAME_", StringComparison.Ordinal) => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status400BadRequest
            };

            return Problem(statusCode: statusCode, title: code, detail: result.Error?.Message);
        }
    }
}
