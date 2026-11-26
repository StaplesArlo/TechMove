using Microsoft.AspNetCore.Mvc;

namespace TechMove.API.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected async Task<IActionResult> HandleRequest<T>(
            Func<Task<T>> action,
            ILogger logger,
            string errorMessage)
        {
            try
            {
                var result = await action();
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, errorMessage);
                return StatusCode(500, new { message = errorMessage });
            }
        }
    }

}
