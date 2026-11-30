using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers.VehicleMaster;

[ApiController]
[Route("api/vehicle-master/vehicle-categories")]
[Produces("application/json")]
public class VehicleCategoriesController : ControllerBase
{
    private readonly IVehicleCategoryService _service;

    public VehicleCategoriesController(IVehicleCategoryService service)
    {
        _service = service;
    }

    /// <summary>
    /// Create a new vehicle category
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleCategoryDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.VehicleCategoryId, tenantId = dto.TenantId }, result);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return ex is ArgumentException
                ? BadRequest(new { message = ex.Message })
                : Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get all vehicle categories for a tenant
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long tenantId)
    {
        var result = await _service.GetAllAsync(tenantId);
        return Ok(result);
    }

    /// <summary>
    /// Get a vehicle category by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id, [FromQuery] long tenantId)
    {
        var result = await _service.GetByIdAsync(id, tenantId);
        if (result == null)
            return NotFound(new { message = $"Vehicle category with ID {id} not found." });

        return Ok(result);
    }

    /// <summary>
    /// Update a vehicle category
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long tenantId, [FromBody] UpdateVehicleCategoryDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, tenantId, dto);
            return Ok(result);
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is KeyNotFoundException ||
            ex is InvalidOperationException)
        {
            if (ex is ArgumentException)
                return BadRequest(new { message = ex.Message });
            if (ex is KeyNotFoundException)
                return NotFound(new { message = ex.Message });

            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Delete a vehicle category
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id, [FromQuery] long tenantId)
    {
        try
        {
            await _service.DeleteAsync(id, tenantId);
            return NoContent();
        }
        catch (Exception ex) when (ex is KeyNotFoundException || ex is InvalidOperationException)
        {
            return ex is KeyNotFoundException
                ? NotFound(new { message = ex.Message })
                : Conflict(new { message = ex.Message });
        }
    }
}
