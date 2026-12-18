using Microsoft.Extensions.Caching.Memory;

namespace TRAMSAPI.Application.Common.Caching;

/// <summary>
/// Shared versioned IMemoryCache helper supporting O(1) global + per-tenant invalidation.
/// </summary>
public static class VersionedCacheHelper
{
    public static long GetMenuCatalogVersion(IMemoryCache cache) =>
        cache.GetOrCreate(CacheKeys.MenuCatalogVersion(), _ => 1L);

    public static void InvalidateMenuCatalog(IMemoryCache cache) =>
        cache.Set(CacheKeys.MenuCatalogVersion(), DateTime.UtcNow.Ticks);

    public static long GetLookupVersion(IMemoryCache cache, long tenantId, string scope) =>
        cache.GetOrCreate(CacheKeys.TenantLookupVersion(tenantId, scope), _ => 1L);

    public static void InvalidateLookup(IMemoryCache cache, long tenantId, string scope) =>
        cache.Set(CacheKeys.TenantLookupVersion(tenantId, scope), DateTime.UtcNow.Ticks);

    public static async Task<T> GetOrCreateTenantLookupAsync<T>(
        IMemoryCache cache,
        string scope,
        long tenantId,
        Func<Task<T>> factory,
        TimeSpan? ttl = null,
        string suffix = "all")
    {
        var globalVersion = GetLookupVersion(cache, 0, scope);
        var tenantVersion = tenantId == 0 ? globalVersion : GetLookupVersion(cache, tenantId, scope);
        var key = CacheKeys.TenantLookupData(scope, tenantId, globalVersion, tenantVersion, suffix);

        if (cache.TryGetValue(key, out T? cached) && cached is not null)
        {
            return cached;
        }

        var loaded = await factory();
        cache.Set(key, loaded, ttl ?? TimeSpan.FromMinutes(10));
        return loaded;
    }
}
