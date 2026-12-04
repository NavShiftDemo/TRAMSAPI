using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Role;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;
    private readonly ICurrentUser _currentUser;

    public RoleService(IRoleRepository roleRepository, ICurrentUser currentUser)
    {
        _roleRepository = roleRepository;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<RoleResponseDto>> CreateRoleAsync(CreateRoleRequestDto request)
    {
        if (!TryGetTenantId(out long tenantId))
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Unauthorized, "Unable to identify the authenticated tenant.");
        }

        string roleName = request.RoleName?.Trim() ?? string.Empty;
        string? description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(roleName))
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Validation, "Role name is required.");
        }

        if (roleName.Length > 50)
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Validation, "Role name cannot exceed 50 characters.");
        }

        if (description?.Length > 255)
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Validation, "Description cannot exceed 255 characters.");
        }

        if (await _roleRepository.RoleNameExistsAsync(tenantId, roleName))
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Conflict, "A role with this name already exists.");
        }

        var role = new Role
        {
            TenantId = tenantId,
            RoleName = roleName,
            Description = description,
            IsSystemRole = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.UserId
        };

        await _roleRepository.AddAsync(role);

        return ServiceResult<RoleResponseDto>.Ok(
            MapToResponse(role), "Role created successfully.");
    }

    public async Task<ServiceResult<List<RoleResponseDto>>> GetAllRolesAsync()
    {
        if (!TryGetTenantId(out long tenantId))
        {
            return ServiceResult<List<RoleResponseDto>>.Fail(
                ServiceErrorType.Unauthorized, "Unable to identify the authenticated tenant.");
        }

        var roles = await _roleRepository.GetAllAsync(tenantId);

        var response = roles.Select(MapToResponse).ToList();

        return ServiceResult<List<RoleResponseDto>>.Ok(
            response, "Roles retrieved successfully.");
    }

    public async Task<ServiceResult<RoleResponseDto>> GetRoleByIdAsync(
        long roleId)
    {
        if (!TryGetTenantId(out long tenantId))
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Unauthorized, "Unable to identify the authenticated tenant.");
        }

        var role = await _roleRepository.GetByIdAsync(tenantId, roleId);

        if (role == null)
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.NotFound, "Role not found.");
        }

        return ServiceResult<RoleResponseDto>.Ok(
            MapToResponse(role), "Role retrieved successfully.");
    }

    public async Task<ServiceResult<RoleResponseDto>> UpdateRoleAsync(
        long roleId,
        UpdateRoleRequestDto request)
    {
        if (!TryGetTenantId(out long tenantId))
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Unauthorized, "Unable to identify the authenticated tenant.");
        }

        var role = await _roleRepository.GetByIdAsync(tenantId, roleId);

        if (role == null)
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.NotFound, "Role not found.");
        }

        string roleName = request.RoleName?.Trim() ?? string.Empty;
        string? description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(roleName))
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Validation, "Role name is required.");
        }

        if (roleName.Length > 50)
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Validation, "Role name cannot exceed 50 characters.");
        }

        if (description?.Length > 255)
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Validation, "Description cannot exceed 255 characters.");
        }

        if (await _roleRepository.RoleNameExistsAsync(
            tenantId, roleName, roleId))
        {
            return ServiceResult<RoleResponseDto>.Fail(
                ServiceErrorType.Conflict, "A role with this name already exists.");
        }

        role.RoleName = roleName;
        role.Description = description;

        await _roleRepository.UpdateAsync(role);

        return ServiceResult<RoleResponseDto>.Ok(
            MapToResponse(role), "Role updated successfully.");
    }

    public async Task<ServiceResult<bool>> UpdateRoleStatusAsync(
        long roleId,
        bool isActive)
    {
        if (!TryGetTenantId(out long tenantId))
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.Unauthorized, "Unable to identify the authenticated tenant.");
        }

        var role = await _roleRepository.GetByIdAsync(tenantId, roleId);

        if (role == null)
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.NotFound, "Role not found.");
        }

        role.IsActive = isActive;

        await _roleRepository.UpdateAsync(role);

        return ServiceResult<bool>.Ok(
            true,
            isActive
                ? "Role activated successfully."
                : "Role deactivated successfully.");
    }

    public async Task<ServiceResult<bool>> DeleteRoleAsync(long roleId)
    {
        if (!TryGetTenantId(out long tenantId))
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.Unauthorized, "Unable to identify the authenticated tenant.");
        }

        var role = await _roleRepository.GetByIdAsync(tenantId, roleId);

        if (role == null)
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.NotFound, "Role not found.");
        }

        if (role.IsSystemRole)
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.Conflict, "System roles cannot be deleted.");
        }

        await _roleRepository.DeleteAsync(role);

        return ServiceResult<bool>.Ok(
            true, "Role deleted successfully.");
    }

    private bool TryGetTenantId(out long tenantId)
    {
        tenantId = 0;

        if (!_currentUser.IsAuthenticated ||
            !_currentUser.TenantId.HasValue ||
            _currentUser.TenantId.Value <= 0)
        {
            return false;
        }

        tenantId = _currentUser.TenantId.Value;
        return true;
    }

    private static RoleResponseDto MapToResponse(Role role)
    {
        return new RoleResponseDto
        {
            RoleId = role.RoleId,
            RoleName = role.RoleName,
            Description = role.Description,
            IsSystemRole = role.IsSystemRole,
            IsActive = role.IsActive,
            CreatedAt = role.CreatedAt
        };
    }
}
