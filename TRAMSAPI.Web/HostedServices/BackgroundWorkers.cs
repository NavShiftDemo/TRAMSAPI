using TRAMSAPI.Infrastructure.Services;

namespace TRAMSAPI.Web.HostedServices;

public sealed class BackgroundAuditHostedService : BackgroundService
{
    private readonly BackgroundWriteService _writeService;

    public BackgroundAuditHostedService(BackgroundWriteService writeService)
    {
        _writeService = writeService;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        _writeService.RunAsync(stoppingToken);

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _writeService.FlushOnShutdownAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }
}

public sealed class DatabaseWarmupHostedService : BackgroundService
{
    private readonly DatabaseWarmupService _warmupService;

    public DatabaseWarmupHostedService(DatabaseWarmupService warmupService)
    {
        _warmupService = warmupService;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        _warmupService.WarmUpAsync(stoppingToken);
}
