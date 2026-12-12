using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Financials;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IFinancialRepository
{
    // AccountNumber
    Task<(IReadOnlyList<AccountNumber> Items, int TotalCount)> GetPagedAccountsAsync(long tenantId, long? userId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<AccountNumber?> GetAccountByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<AccountNumber> AddAccountAsync(AccountNumber entity, CancellationToken ct = default);
    Task UpdateAccountAsync(AccountNumber entity, CancellationToken ct = default);

    // AmountTally
    Task<(IReadOnlyList<AmountTally> Items, int TotalCount)> GetPagedTalliesAsync(long tenantId, AmountTallyFilterDto filter, CancellationToken ct = default);
    Task<AmountTally?> GetTallyByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<AmountTally> AddTallyAsync(AmountTally entity, CancellationToken ct = default);
    Task UpdateTallyAsync(AmountTally entity, CancellationToken ct = default);

    // SalaryConfig
    Task<(IReadOnlyList<SalaryConfig> Items, int TotalCount)> GetPagedSalaryConfigsAsync(long tenantId, long? userId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<SalaryConfig?> GetSalaryConfigByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<bool> SalaryConfigExistsForUserAsync(long tenantId, long userId, long? excludeId = null, CancellationToken ct = default);
    Task<SalaryConfig> AddSalaryConfigAsync(SalaryConfig entity, CancellationToken ct = default);
    Task UpdateSalaryConfigAsync(SalaryConfig entity, CancellationToken ct = default);

    Task<bool> UserExistsAsync(long tenantId, long userId, CancellationToken ct = default);

    // Reports
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(long tenantId, CancellationToken ct = default);
    Task<PagedResultDto<FinancialReportRowDto>> GetFinancialReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default);
    Task<PagedResultDto<VehicleUtilizationReportRowDto>> GetVehicleUtilizationReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default);
    Task<PagedResultDto<DriverPayrollReportRowDto>> GetDriverPayrollReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default);
}

public interface IIfscLookupService
{
    Task<ServiceResult<IfscLookupDto>> LookupAsync(string ifsc, CancellationToken ct = default);
}

public interface IAccountNumberProtector
{
    string Encrypt(string plainAccountNo);
    string Mask(AccountNumber account);
}

public interface IAccountNumberService
{
    Task<ServiceResult<PagedResultDto<AccountNumberDto>>> GetAllAsync(long tenantId, long? userId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<AccountNumberDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<ServiceResult<AccountNumberDto>> CreateAsync(long tenantId, long actorUserId, CreateAccountNumberRequest request, CancellationToken ct = default);
    Task<ServiceResult<AccountNumberDto>> UpdateAsync(long tenantId, long id, UpdateAccountNumberRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}

public interface IAmountTallyService
{
    Task<ServiceResult<PagedResultDto<AmountTallyDto>>> GetAllAsync(long tenantId, AmountTallyFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<AmountTallyDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<ServiceResult<AmountTallyDto>> CreateAsync(long tenantId, long actorUserId, CreateAmountTallyRequest request, CancellationToken ct = default);
    Task<ServiceResult<AmountTallyDto>> UpdateAsync(long tenantId, long id, UpdateAmountTallyRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}

public interface ISalaryConfigService
{
    Task<ServiceResult<PagedResultDto<SalaryConfigDto>>> GetAllAsync(long tenantId, long? userId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<SalaryConfigDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<ServiceResult<SalaryConfigDto>> CreateAsync(long tenantId, long actorUserId, CreateSalaryConfigRequest request, CancellationToken ct = default);
    Task<ServiceResult<SalaryConfigDto>> UpdateAsync(long tenantId, long id, UpdateSalaryConfigRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}

public interface IReportService
{
    Task<ServiceResult<DashboardSummaryDto>> GetDashboardSummaryAsync(long tenantId, CancellationToken ct = default);
    Task<ServiceResult<PagedResultDto<FinancialReportRowDto>>> GetFinancialReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<PagedResultDto<VehicleUtilizationReportRowDto>>> GetVehicleUtilizationReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<PagedResultDto<DriverPayrollReportRowDto>>> GetDriverPayrollReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default);
}
