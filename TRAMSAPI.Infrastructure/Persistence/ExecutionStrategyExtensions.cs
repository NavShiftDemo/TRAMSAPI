using Microsoft.EntityFrameworkCore;

namespace TRAMSAPI.Infrastructure.Persistence;

internal static class ExecutionStrategyExtensions
{
    public static Task ExecuteInTransactionAsync(
        this DbContext context,
        Func<CancellationToken, Task> operation,
        CancellationToken ct = default) =>
        context.ExecuteInTransactionAsync(async token =>
        {
            await operation(token);
            return true;
        }, ct);

    public static async Task<TResult> ExecuteInTransactionAsync<TResult>(
        this DbContext context,
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken ct = default)
    {
        var strategy = context.Database.CreateExecutionStrategy();
        var attempt = 0;

        return await strategy.ExecuteAsync(async () =>
        {
            // Clear stale tracked entities if NpgsqlRetryingExecutionStrategy retries after a transient failure.
            if (attempt++ > 0)
            {
                context.ChangeTracker.Clear();
            }

            await using var tx = await context.Database.BeginTransactionAsync(ct);
            try
            {
                var result = await operation(ct);
                await tx.CommitAsync(ct);
                return result;
            }
            catch
            {
                await tx.RollbackAsync(CancellationToken.None);
                throw;
            }
        });
    }
}
