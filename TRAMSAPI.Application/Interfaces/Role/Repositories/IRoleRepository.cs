using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IRoleRepository
{
    Task<bool> RoleNameExistsAsync(
        long tenantId,
        string roleName,
        long? excludeRoleId = null);

    Task<Role?> GetByIdAsync(long tenantId, long roleId);

    Task<List<Role>> GetAllAsync(long tenantId);

    Task AddAsync(Role role);

    Task UpdateAsync(Role role);

    Task DeleteAsync(Role role);
}
