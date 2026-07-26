using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManager.Core.Common;

namespace TaskManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseAppController : ControllerBase
    {
        /// <summary>
        /// Handles the Generic Result and converts it to the appropriate ActionResult.
        /// </summary>
        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result == null)
                return StatusCode(StatusCodes.Status500InternalServerError, "Result object is null.");

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Handles the Non-Generic Result (Commands like Delete/Update) and converts it to the appropriate ActionResult.
        /// </summary>
        protected IActionResult HandleResult(Result result)
        {
            if (result == null)
                return StatusCode(StatusCodes.Status500InternalServerError, "Result object is null.");

            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Safely gets the current user ID from JWT claims without throwing exceptions.
        /// </summary>
        protected Guid? GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return null;
            }

            return userId;
        }
    }
}
