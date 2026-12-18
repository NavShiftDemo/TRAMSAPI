using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.Common.Caching;
using TRAMSAPI.Application.DTOs.System;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Services;

/// <summary>
/// Warms up EF Core model compilation, pooled PostgreSQL connections, and global catalog caches after host start.
/// </summary>
public sealed class DatabaseWarmupService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<DatabaseWarmupService> _logger;

    public DatabaseWarmupService(
        IServiceScopeFactory scopeFactory,
        IMemoryCache memoryCache,
        ILogger<DatabaseWarmupService> logger)
    {
        _scopeFactory = scopeFactory;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task WarmUpAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            IReadOnlyList<TableListDto> tables = await db.TablesList
                .AsNoTracking()
                .OrderBy(t => t.TableListId)
                .Select(t => new TableListDto
                {
                    TableListId = t.TableListId,
                    TableName = t.TableName,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync(stoppingToken);
            _memoryCache.Set(CacheKeys.TableListAll(), tables, TimeSpan.FromMinutes(30));

            var catalogVersion = VersionedCacheHelper.GetMenuCatalogVersion(_memoryCache);
            var menus = await db.MenuMasters
                .AsNoTracking()
                .Include(m => m.ParentMenu)
                .OrderBy(m => m.ParentMenuId == null ? 0 : 1)
                .ThenBy(m => m.DisplayOrder)
                .ThenBy(m => m.MenuId)
                .ToListAsync(stoppingToken);
            _memoryCache.Set(CacheKeys.TenantLookupData("menus-list", 0, catalogVersion, catalogVersion), menus, TimeSpan.FromMinutes(10));
            var activeMenuActions = await db.MenuActionMappings
                .AsNoTracking()
                .Include(m => m.Menu)
                    .ThenInclude(menu => menu!.ParentMenu)
                .Include(m => m.Action)
                .Where(m => m.IsActive && m.Menu != null && m.Menu.IsActive && m.Action != null && m.Action.IsActive)
                .OrderBy(m => m.Menu!.ParentMenuId == null ? 0 : 1)
                .ThenBy(m => m.Menu!.DisplayOrder)
                .ThenBy(m => m.Menu!.MenuId)
                .ThenBy(m => m.ActionId)
                .ToListAsync(stoppingToken);
            _memoryCache.Set(CacheKeys.ActiveMenuActions(catalogVersion), activeMenuActions, TimeSpan.FromMinutes(10));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Ignore shutdown cancellations
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Non-fatal database warmup error on startup.");
        }
    }
}
