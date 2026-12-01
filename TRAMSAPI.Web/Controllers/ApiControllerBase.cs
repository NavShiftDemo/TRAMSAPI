using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Web.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected async Task<IActionResult> ExecuteAsync(
        ILogger logger,
        Func<Task<IActionResult>> action,
        string operation)
    {
        try
        {
            return await action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled error while {Operation}", operation);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = $"An unexpected error occurred while {operation}."
            });
        }
    }

    protected IActionResult MapError<T>(ServiceResult<T> result)
    {
        return result.ErrorType switch
        {
            ServiceErrorType.Unauthorized => Unauthorized(new { message = result.Message }),
            ServiceErrorType.NotFound => NotFound(new { message = result.Message }),
            ServiceErrorType.Conflict => Conflict(new { message = result.Message }),
            ServiceErrorType.InternalError => StatusCode(StatusCodes.Status500InternalServerError, new { message = result.Message }),
            _ => BadRequest(new { message = result.Message })
        };
    }
}
