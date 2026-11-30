using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IMenuRepository
{
    Task<bool> MenuKeyExistsAsync(string menuKey, long? excludeMenuId = null);

    Task<MenuMaster?> GetByIdAsync(long menuId);

    Task<List<MenuMaster>> GetAllAsync();

    Task AddAsync(MenuMaster menu);

    Task UpdateAsync(MenuMaster menu);
}
