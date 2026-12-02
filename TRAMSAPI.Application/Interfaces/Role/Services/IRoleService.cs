using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Role;

namespace TRAMSAPI.Application.Interfaces;

public interface IRoleService
{
    Task<ServiceResult<RoleResponseDto>> CreateRoleAsync(
        CreateRoleRequestDto request);

    Task<ServiceResult<List<RoleResponseDto>>> GetAllRolesAsync();

    Task<ServiceResult<RoleResponseDto>> GetRoleByIdAsync(long roleId);

    Task<ServiceResult<RoleResponseDto>> UpdateRoleAsync(
        long roleId,
        UpdateRoleRequestDto request);

    Task<ServiceResult<bool>> UpdateRoleStatusAsync(
        long roleId,
        bool isActive);

    Task<ServiceResult<bool>> DeleteRoleAsync(long roleId);
}
