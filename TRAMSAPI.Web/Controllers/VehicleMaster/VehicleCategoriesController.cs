using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.VehicleMaster;

[ApiController]
[Route("api/vehicle-master/vehicle-categories")]
[Produces("application/json")]
[Authorize]
public class VehicleCategoriesController : ApiControllerBase
{
    private readonly IVehicleCategoryService _service;

    public VehicleCategoriesController(IVehicleCategoryService service, ICurrentUser currentUser)
        : base(currentUser)
    {
        _service = service;
    }

    /// <summary>
    /// Create a new vehicle category
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleCategoryDto dto)
    {
        if (!TryResolveTenantAndUser(dto.TenantId, out var resolvedTenantId, out var resolvedUserId, out var error))
            return error!;

        dto.TenantId = resolvedTenantId;
        dto.CreatedBy = resolvedUserId;

        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.VehicleCategoryId, tenantId = resolvedTenantId }, result);
    }

    /// <summary>
    /// Get all vehicle categories for a tenant
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long? tenantId = null)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetAllAsync(resolvedTenantId);
        return Ok(result);
    }

    /// <summary>
    /// Get a vehicle category by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id, [FromQuery] long? tenantId = null)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetByIdAsync(id, resolvedTenantId);
        if (result == null)
            return NotFound(new { message = $"Vehicle category with ID {id} not found." });

        return Ok(result);
    }

    /// <summary>
    /// Update a vehicle category
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long? tenantId, [FromBody] UpdateVehicleCategoryDto dto)
    {
        if (!TryResolveTenantAndUser(tenantId, out var resolvedTenantId, out var resolvedUserId, out var error))
            return error!;

        dto.UpdatedBy = resolvedUserId;

        var result = await _service.UpdateAsync(id, resolvedTenantId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete a vehicle category
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id, [FromQuery] long? tenantId = null)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        await _service.DeleteAsync(id, resolvedTenantId);
        return NoContent();
    }
}
