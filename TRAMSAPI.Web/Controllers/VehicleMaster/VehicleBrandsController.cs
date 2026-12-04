using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.VehicleMaster;

[Route("api/vehicle-master/vehicle-brands")]
public class VehicleBrandsController : ApiControllerBase
{
    private readonly IVehicleBrandService _service;

    public VehicleBrandsController(IVehicleBrandService service, ICurrentUser currentUser)
        : base(currentUser)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleBrandDto dto)
    {
        if (!TryResolveMasterWriteContext(dto.TenantId, out var resolvedTenantId, out var resolvedUserId, out var error))
            return error!;

        dto.TenantId = resolvedTenantId;
        dto.CreatedBy = resolvedUserId;

        var result = await _service.CreateAsync(dto);
        return CreatedFromServiceResult(result, nameof(GetById), new { id = result.Data?.VehicleBrandId, tenantId = resolvedTenantId });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilterDto filter)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetAllAsync(resolvedTenantId, filter);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, [FromQuery] long? tenantId = null)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetByIdAsync(id, resolvedTenantId);
        return FromServiceResult(result);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long? tenantId, [FromBody] UpdateVehicleBrandDto dto)
    {
        if (!TryResolveTenantAndUser(tenantId, out var resolvedTenantId, out var resolvedUserId, out var error))
            return error!;

        dto.UpdatedBy = resolvedUserId;
        var result = await _service.UpdateAsync(id, resolvedTenantId, dto, IsDeveloper);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, [FromQuery] long? tenantId = null)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.DeleteAsync(id, resolvedTenantId, IsDeveloper);
        return FromServiceResult(result);
    }
}
