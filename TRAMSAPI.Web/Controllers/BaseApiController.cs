using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Web.Controllers;

/// <summary>
/// Base controller providing shared response mapping from <see cref="MaintenanceResult{T}"/>.
/// </summary>
[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult FromServiceResult<T>(MaintenanceResult<T> result)
    {
        return StatusCode(result.StatusCode, result.Response);
    }

    protected IActionResult CreatedFromServiceResult<T>(
        MaintenanceResult<T> result,
        string actionName,
        object? routeValues)
    {
        if (result.StatusCode == StatusCodes.Status201Created)
        {
            return CreatedAtAction(actionName, routeValues, result.Response);
        }

        return StatusCode(result.StatusCode, result.Response);
    }
}
