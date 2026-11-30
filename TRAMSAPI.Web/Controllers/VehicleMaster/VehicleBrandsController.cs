using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers.VehicleMaster;

[ApiController]
[Route("api/vehicle-master/vehicle-brands")]
[Produces("application/json")]
public class VehicleBrandsController : ControllerBase
{
    private readonly IVehicleBrandService _service;

    public VehicleBrandsController(IVehicleBrandService service)
    {
        _service = service;
    }

    /// <summary>
    /// Create a new vehicle brand
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleBrandDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.VehicleBrandId, tenantId = dto.TenantId }, result);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return ex is ArgumentException
                ? BadRequest(new { message = ex.Message })
                : Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get all vehicle brands for a tenant
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long tenantId)
    {
        var result = await _service.GetAllAsync(tenantId);
        return Ok(result);
    }

    /// <summary>
    /// Get a vehicle brand by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id, [FromQuery] long tenantId)
    {
        var result = await _service.GetByIdAsync(id, tenantId);
        if (result == null)
            return NotFound(new { message = $"Vehicle brand with ID {id} not found." });

        return Ok(result);
    }

    /// <summary>
    /// Update a vehicle brand
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long tenantId, [FromBody] UpdateVehicleBrandDto dto)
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
    /// Delete a vehicle brand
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
