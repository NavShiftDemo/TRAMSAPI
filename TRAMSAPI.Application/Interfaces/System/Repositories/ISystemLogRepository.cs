using TRAMSAPI.Application.DTOs.System;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface ISystemLogRepository
{
    Task<(IReadOnlyList<ErrorLog> Items, int TotalCount)> GetPagedErrorLogsAsync(long? scopedTenantId, ErrorLogFilterDto filter, CancellationToken cancellationToken = default);
    Task<ErrorLog?> GetErrorLogByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ErrorLog> AddErrorLogAsync(ErrorLog errorLog, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<DataAudit> Items, int TotalCount)> GetPagedDataAuditsAsync(long? scopedTenantId, DataAuditFilterDto filter, CancellationToken cancellationToken = default);
    Task<DataAudit?> GetDataAuditByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TableList>> GetAllTablesAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<UserLoginHistory> Items, int TotalCount)> GetPagedLoginHistoriesAsync(long? scopedTenantId, UserLoginHistoryFilterDto filter, CancellationToken cancellationToken = default);
}
