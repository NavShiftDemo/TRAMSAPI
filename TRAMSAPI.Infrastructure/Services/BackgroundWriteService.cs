using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Services;

/// <summary>
/// Batches and persists DataAudit and UserLoginHistory writes asynchronously so HTTP responses do not block on audit I/O.
/// </summary>
public sealed class BackgroundWriteService : IBackgroundWriteQueue
{
    private const int MaxBatchItems = 64;

    private readonly Channel<object> _channel = Channel.CreateBounded<object>(new BoundedChannelOptions(4096)
    {
        FullMode = BoundedChannelFullMode.DropOldest,
        SingleReader = true,
        SingleWriter = false
    });

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BackgroundWriteService> _logger;

    public BackgroundWriteService(
        IServiceScopeFactory scopeFactory,
        ILogger<BackgroundWriteService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public void EnqueueDataAudits(IReadOnlyList<DataAudit> audits)
    {
        if (audits.Count == 0) return;
        if (!_channel.Writer.TryWrite(audits))
        {
            _logger.LogWarning("Dropped {Count} background data audit entries because the queue was full.", audits.Count);
        }
    }

    public void EnqueueLoginHistory(UserLoginHistory history)
    {
        if (!_channel.Writer.TryWrite(history))
        {
            _logger.LogWarning("Dropped background login history entry because the queue was full.");
        }
    }

    public async Task RunAsync(CancellationToken stoppingToken)
    {
        var reader = _channel.Reader;
        while (await reader.WaitToReadAsync(stoppingToken))
        {
            await DrainAvailableAsync(stoppingToken);
        }
    }

    public async Task FlushOnShutdownAsync(CancellationToken cancellationToken)
    {
        _channel.Writer.TryComplete();
        try
        {
            await DrainAvailableAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to drain remaining background audit items during shutdown.");
        }
    }

    private async Task DrainAvailableAsync(CancellationToken ct)
    {
        var audits = new List<DataAudit>();
        var histories = new List<UserLoginHistory>();
        var count = 0;

        while (count < MaxBatchItems && _channel.Reader.TryRead(out var item))
        {
            count++;
            switch (item)
            {
                case IReadOnlyList<DataAudit> auditBatch:
                    audits.AddRange(auditBatch);
                    break;
                case UserLoginHistory history:
                    histories.Add(history);
                    break;
            }
        }

        if (audits.Count == 0 && histories.Count == 0)
            return;

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (audits.Count > 0)
                await db.DataAudits.AddRangeAsync(audits, ct);

            if (histories.Count > 0)
                await db.UserLoginHistories.AddRangeAsync(histories, ct);

            await db.SaveChangesAsAuditDirectAsync(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Host shutting down
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed persisting background audit/history batch ({AuditCount} audits, {HistoryCount} histories).",
                audits.Count, histories.Count);
        }
    }
}
