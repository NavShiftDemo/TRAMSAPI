using Microsoft.EntityFrameworkCore;

namespace TRAMSAPI.Infrastructure.Persistence;

internal sealed class PagedRow<T>
{
    public int TotalCount { get; init; }
    public T Item { get; init; } = default!;
}

internal static class PagedQueryHelper
{
    /// <summary>
    /// Executes COUNT(*) and page projection in a single database round-trip using a scalar subquery,
    /// falling back to a separate count only when requesting an empty page past page 1.
    /// </summary>
    public static async Task<(IReadOnlyList<TResult> Items, int TotalCount)> ExecutePagedAsync<TSource, TResult>(
        IQueryable<TSource> countSource,
        IQueryable<TResult> projectedPageQuery,
        int pageNumber,
        CancellationToken ct = default)
    {
        var rows = await projectedPageQuery
            .Select(item => new PagedRow<TResult>
            {
                TotalCount = countSource.Count(),
                Item = item
            })
            .ToListAsync(ct);

        if (rows.Count > 0)
        {
            return (rows.Select(r => r.Item).ToList(), rows[0].TotalCount);
        }

        var total = pageNumber > 1 ? await countSource.CountAsync(ct) : 0;
        return (Array.Empty<TResult>(), total);
    }
}
