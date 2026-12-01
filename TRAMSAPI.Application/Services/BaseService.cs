using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.Services;

/// <summary>
/// Shared helpers for application services.
/// </summary>
public abstract class BaseService
{
    private readonly ILogger _logger;

    protected BaseService(ILogger logger)
    {
        _logger = logger;
    }

    protected MaintenanceResult<T> HandleException<T>(Exception ex, string operation, CancellationToken cancellationToken)
    {
        if (ex is OperationCanceledException && cancellationToken.IsCancellationRequested)
        {
            throw ex;
        }

        _logger.LogError(ex, "Error while {Operation}", operation);

        if (ex.GetType().Name == "DbUpdateException")
        {
            return MaintenanceResult<T>.InternalServerError(
                $"A database error occurred while {operation}: {ex.InnerException?.Message ?? ex.Message}");
        }

        return MaintenanceResult<T>.InternalServerError($"An unexpected error occurred while {operation}.");
    }

    protected static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
