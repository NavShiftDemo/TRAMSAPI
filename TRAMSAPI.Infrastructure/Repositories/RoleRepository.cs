using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _context;

    public RoleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> RoleNameExistsAsync(long tenantId, string roleName, long? excludeRoleId = null)
    {
        var query = _context.Roles
            .Where(r => r.TenantId == tenantId && r.RoleName.ToLower() == roleName.ToLower());

        if (excludeRoleId.HasValue)
        {
            query = query.Where(r => r.RoleId != excludeRoleId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<Role?> GetByIdAsync(long tenantId, long roleId)
    {
        return await _context.Roles
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.RoleId == roleId);
    }

    public async Task<List<Role>> GetAllAsync(long tenantId)
    {
        return await _context.Roles
            .Where(r => r.TenantId == tenantId)
            .OrderBy(r => r.RoleId)
            .ToListAsync();
    }

    public async Task AddAsync(Role role)
    {
        await _context.Roles.AddAsync(role);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Role role)
    {
        _context.Roles.Update(role);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Role role)
    {
        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();
    }
}
