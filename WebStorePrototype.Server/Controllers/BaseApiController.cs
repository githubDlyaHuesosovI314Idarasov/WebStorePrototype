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
            if(result.IsSuccess)
            {
                return Ok();
            }
            
            var statusCode = result.Error?.Code switch
            {
                "INVALID_REQUEST" => StatusCodes.Status400BadRequest,
                "INVALID_EMAIL" => StatusCodes.Status400BadRequest,
                "INVALID_CURRENT_EMAIL" => StatusCodes.Status400BadRequest,
                "INVALID_CODE" => StatusCodes.Status400BadRequest,
                "INVALID_PHONE_NUMBER" => StatusCodes.Status400BadRequest,
                "EMAIL_ALREADY_EXISTS" => StatusCodes.Status409Conflict,
                "INVALID_CURRENT_PASSWORD" => StatusCodes.Status400BadRequest,
                "CHANGE_PASSWORD_FAILED" => StatusCodes.Status400BadRequest,
                "DAILY_LIMIT_EXCEEDED" => StatusCodes.Status429TooManyRequests,
                "EMAIL_CHANGE_FAILED" => StatusCodes.Status400BadRequest,
                "USER_UNAVAILABLE" => StatusCodes.Status404NotFound,
                "TOO_MANY_REQUESTS" => StatusCodes.Status429TooManyRequests,
                "TOO_MANY_ATTEMPTS" => StatusCodes.Status429TooManyRequests,
                "INVALID" => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };

            return Problem(statusCode: statusCode, title: result.Error?.Code, detail: result.Error?.Message);
        }
    }
}
