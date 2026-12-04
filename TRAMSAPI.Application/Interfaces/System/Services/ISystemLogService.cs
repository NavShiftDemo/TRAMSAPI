using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.System;

namespace TRAMSAPI.Application.Interfaces;

public interface ISystemLogService
{
    Task<ServiceResult<PagedResultDto<ErrorLogDto>>> GetErrorLogsAsync(ErrorLogFilterDto filter, CancellationToken cancellationToken = default);
    Task<ServiceResult<ErrorLogDto>> GetErrorLogByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ServiceResult<ErrorLogDto>> LogClientErrorAsync(CreateClientErrorLogRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<PagedResultDto<DataAuditDto>>> GetDataAuditsAsync(DataAuditFilterDto filter, CancellationToken cancellationToken = default);
    Task<ServiceResult<DataAuditDto>> GetDataAuditByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<ServiceResult<PagedResultDto<TableListDto>>> GetTablesAsync(PaginationFilterDto filter, CancellationToken cancellationToken = default);

    Task<ServiceResult<PagedResultDto<UserLoginHistoryDto>>> GetLoginHistoriesAsync(UserLoginHistoryFilterDto filter, CancellationToken cancellationToken = default);
}
