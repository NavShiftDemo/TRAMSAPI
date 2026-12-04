using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Role;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers.AccessControl;

[ApiController]
[Route("api/roles")]
[Authorize]
public class RoleController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RoleController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    // Create role - Developer only
    [HttpPost]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> CreateRole(
        CreateRoleRequestDto request)
    {
        var result = await _roleService.CreateRoleAsync(request);

        if (!result.Success)
        {
            return MapErrorResponse<RoleResponseDto>(result);
        }

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<RoleResponseDto>.Ok(
                result.Data!,
                result.Message));
    }

    // Get all roles - Any authenticated user
    [HttpGet]
    public async Task<IActionResult> GetAllRoles()
    {
        var result = await _roleService.GetAllRolesAsync();

        if (!result.Success)
        {
            return MapErrorResponse<List<RoleResponseDto>>(result);
        }

        return Ok(ApiResponse<List<RoleResponseDto>>.Ok(
            result.Data!,
            result.Message));
    }

    // Get role by ID - Any authenticated user
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetRoleById(long id)
    {
        var result = await _roleService.GetRoleByIdAsync(id);

        if (!result.Success)
        {
            return MapErrorResponse<RoleResponseDto>(result);
        }

        return Ok(ApiResponse<RoleResponseDto>.Ok(
            result.Data!,
            result.Message));
    }

    // Update role - Developer only
    [HttpPut("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateRole(
        long id,
        UpdateRoleRequestDto request)
    {
        var result = await _roleService.UpdateRoleAsync(id, request);

        if (!result.Success)
        {
            return MapErrorResponse<RoleResponseDto>(result);
        }

        return Ok(ApiResponse<RoleResponseDto>.Ok(
            result.Data!,
            result.Message));
    }

    // Activate / Deactivate role - Developer only
    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateRoleStatus(
        long id,
        UpdateRoleStatusRequestDto request)
    {
        var result = await _roleService.UpdateRoleStatusAsync(
            id,
            request.IsActive);

        if (!result.Success)
        {
            return MapErrorResponse<bool>(result);
        }

        return Ok(ApiResponse<bool>.Ok(
            result.Data!,
            result.Message));
    }

    // Delete role - Developer only
    [HttpDelete("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> DeleteRole(long id)
    {
        var result = await _roleService.DeleteRoleAsync(id);

        if (!result.Success)
        {
            return MapErrorResponse<bool>(result);
        }

        return Ok(ApiResponse<bool>.Ok(
            result.Data!,
            result.Message));
    }

    private IActionResult MapErrorResponse<T>(ServiceResult<T> result)
    {
        var response = ApiResponse<T>.Fail(result.Message);

        return result.ErrorType switch
        {
            ServiceErrorType.Validation => BadRequest(response),
            ServiceErrorType.NotFound => NotFound(response),
            ServiceErrorType.Conflict => Conflict(response),
            ServiceErrorType.Unauthorized => Unauthorized(response),
            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                response)
        };
    }
}
