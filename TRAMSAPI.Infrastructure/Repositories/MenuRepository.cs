
using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories;

public class MenuRepository : IMenuRepository
{
    private readonly ApplicationDbContext _context;

    public MenuRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> MenuKeyExistsAsync(
        string menuKey,
        long? excludeMenuId = null)
    {
        var query = _context.MenuMasters
            .Where(m => m.MenuKey == menuKey);

        if (excludeMenuId.HasValue)
        {
            query = query.Where(m => m.MenuId != excludeMenuId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<MenuMaster?> GetByIdAsync(long menuId)
    {
        return await _context.MenuMasters
            .FirstOrDefaultAsync(m => m.MenuId == menuId);
    }

    public async Task<List<MenuMaster>> GetAllAsync()
    {
        return await _context.MenuMasters
            .OrderBy(m => m.MenuId)
            .ToListAsync();
    }

    public async Task AddAsync(MenuMaster menu)
    {
        await _context.MenuMasters.AddAsync(menu);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MenuMaster menu)
    {
        _context.MenuMasters.Update(menu);
        await _context.SaveChangesAsync();
    }
}
