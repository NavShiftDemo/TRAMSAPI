using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers.VehicleMaster;

[ApiController]
[Route("api/vehicle-master/fuel-types")]
[Produces("application/json")]
public class FuelTypesController : ControllerBase
{
    private readonly IFuelTypeService _service;

    public FuelTypesController(IFuelTypeService service)
    {
        _service = service;
    }

    /// <summary>
    /// Create a new fuel type
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFuelTypeDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.FuelTypeId, tenantId = dto.TenantId }, result);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return ex is ArgumentException
                ? BadRequest(new { message = ex.Message })
                : Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get all fuel types for a tenant
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long tenantId)
    {
        var result = await _service.GetAllAsync(tenantId);
        return Ok(result);
    }

    /// <summary>
    /// Get a fuel type by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id, [FromQuery] long tenantId)
    {
        var result = await _service.GetByIdAsync(id, tenantId);
        if (result == null)
            return NotFound(new { message = $"Fuel type with ID {id} not found." });

        return Ok(result);
    }

    /// <summary>
    /// Update a fuel type
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long tenantId, [FromBody] UpdateFuelTypeDto dto)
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
    /// Delete a fuel type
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
