using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Financials;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class AccountNumberService : BaseService, IAccountNumberService
{
    private static readonly Regex AccountDigitsRegex = new(@"^\d{6,20}$", RegexOptions.Compiled);
    private readonly IFinancialRepository _repo;
    private readonly IAccountNumberProtector _protector;

    public AccountNumberService(
        IFinancialRepository repo,
        IAccountNumberProtector protector,
        ILogger<AccountNumberService> logger) : base(logger)
    {
        _repo = repo;
        _protector = protector;
    }

    public Task<ServiceResult<PagedResultDto<AccountNumberDto>>> GetAllAsync(long tenantId, long? userId, PaginationFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedAccountsAsync(tenantId, userId, filter, ct);
            return ServiceResult<PagedResultDto<AccountNumberDto>>.Ok(
                PagedResultDto<AccountNumberDto>.Create(items.Select(MapAccount).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving bank accounts");

    public Task<ServiceResult<AccountNumberDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetAccountByIdAsync(tenantId, id, ct);
            return entity == null
                ? ServiceResult<AccountNumberDto>.NotFound($"Bank account {id} not found.")
                : ServiceResult<AccountNumberDto>.Ok(MapAccount(entity));
        }, $"retrieving bank account {id}");

    public Task<ServiceResult<AccountNumberDto>> CreateAsync(long tenantId, long actorUserId, CreateAccountNumberRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (!await _repo.UserExistsAsync(tenantId, request.UserId, ct))
                return ServiceResult<AccountNumberDto>.NotFound($"User {request.UserId} not found.");

            var digits = request.AccountNo.Trim();
            if (!AccountDigitsRegex.IsMatch(digits))
                return ServiceResult<AccountNumberDto>.BadRequest("Enter a valid account number (6-20 digits).");

            var last4 = int.Parse(digits[^4..]);

            var entity = new AccountNumber
            {
                TenantId = tenantId,
                UserId = request.UserId,
                AccountNo = _protector.Encrypt(digits),
                Nonencrypted = last4,
                BankName = request.BankName.Trim(),
                IFSC = request.IFSC.Trim().ToUpperInvariant(),
                BranchName = request.BranchName.Trim(),
                MobileNumber = request.MobileNumber.Trim(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddAccountAsync(entity, ct);
            return ServiceResult<AccountNumberDto>.Created(MapAccount(created), "Bank account added successfully.");
        }, "creating bank account");

    public Task<ServiceResult<AccountNumberDto>> UpdateAsync(long tenantId, long id, UpdateAccountNumberRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetAccountByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<AccountNumberDto>.NotFound($"Bank account {id} not found.");

            if (!string.IsNullOrWhiteSpace(request.AccountNo))
            {
                var digits = request.AccountNo.Trim();
                if (!AccountDigitsRegex.IsMatch(digits))
                    return ServiceResult<AccountNumberDto>.BadRequest("Enter a valid account number (6-20 digits).");

                entity.AccountNo = _protector.Encrypt(digits);
                entity.Nonencrypted = int.Parse(digits[^4..]);
            }

            entity.BankName = request.BankName.Trim();
            entity.IFSC = request.IFSC.Trim().ToUpperInvariant();
            entity.BranchName = request.BranchName.Trim();
            entity.MobileNumber = request.MobileNumber.Trim();

            await _repo.UpdateAccountAsync(entity, ct);
            return ServiceResult<AccountNumberDto>.Ok(MapAccount(entity), "Bank account updated successfully.");
        }, $"updating bank account {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetAccountByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Bank account {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateAccountAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Bank account deleted successfully.");
        }, $"deleting bank account {id}");

    private AccountNumberDto MapAccount(AccountNumber a) => new()
    {
        AccountId = a.AccountId,
        TenantId = a.TenantId,
        UserId = a.UserId,
        UserName = a.User?.Name,
        AccountNo = _protector.Mask(a),
        Nonencrypted = a.Nonencrypted,
        BankName = a.BankName,
        IFSC = a.IFSC,
        BranchName = a.BranchName,
        MobileNumber = a.MobileNumber,
        CreatedAt = a.CreatedAt
    };
}

public class AmountTallyService : BaseService, IAmountTallyService
{
    private readonly IFinancialRepository _repo;

    public AmountTallyService(IFinancialRepository repo, ILogger<AmountTallyService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<AmountTallyDto>>> GetAllAsync(long tenantId, AmountTallyFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate > filter.ToDate)
                return ServiceResult<PagedResultDto<AmountTallyDto>>.BadRequest("FromDate cannot be later than ToDate.");

            var (items, total) = await _repo.GetPagedTalliesAsync(tenantId, filter, ct);
            return ServiceResult<PagedResultDto<AmountTallyDto>>.Ok(
                PagedResultDto<AmountTallyDto>.Create(items.Select(MapTally).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving amount tallies");

    public Task<ServiceResult<AmountTallyDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetTallyByIdAsync(tenantId, id, ct);
            return entity == null
                ? ServiceResult<AmountTallyDto>.NotFound($"Amount tally {id} not found.")
                : ServiceResult<AmountTallyDto>.Ok(MapTally(entity));
        }, $"retrieving amount tally {id}");

    public Task<ServiceResult<AmountTallyDto>> CreateAsync(long tenantId, long actorUserId, CreateAmountTallyRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (!await _repo.UserExistsAsync(tenantId, request.UserId, ct))
                return ServiceResult<AmountTallyDto>.NotFound($"User {request.UserId} not found.");

            var entity = new AmountTally
            {
                TenantId = tenantId,
                UserId = request.UserId,
                Amount = request.Amount,
                TransactionType = request.TransactionType,
                Incentive = request.Incentive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddTallyAsync(entity, ct);
            return ServiceResult<AmountTallyDto>.Created(MapTally(created), "Amount tally entry recorded successfully.");
        }, "creating amount tally");

    public Task<ServiceResult<AmountTallyDto>> UpdateAsync(long tenantId, long id, UpdateAmountTallyRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetTallyByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<AmountTallyDto>.NotFound($"Amount tally {id} not found.");

            entity.Amount = request.Amount;
            entity.TransactionType = request.TransactionType;
            entity.Incentive = request.Incentive;

            await _repo.UpdateTallyAsync(entity, ct);
            return ServiceResult<AmountTallyDto>.Ok(MapTally(entity), "Amount tally updated successfully.");
        }, $"updating amount tally {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetTallyByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Amount tally {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateTallyAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Amount tally deleted successfully.");
        }, $"deleting amount tally {id}");

    private static AmountTallyDto MapTally(AmountTally t) => new()
    {
        AmountTallyId = t.AmountTallyId,
        TenantId = t.TenantId,
        UserId = t.UserId,
        UserName = t.User?.Name,
        Amount = t.Amount,
        TransactionType = t.TransactionType,
        Incentive = t.Incentive,
        CreatedAt = t.CreatedAt
    };
}

public class SalaryConfigService : BaseService, ISalaryConfigService
{
    private readonly IFinancialRepository _repo;

    public SalaryConfigService(IFinancialRepository repo, ILogger<SalaryConfigService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<SalaryConfigDto>>> GetAllAsync(long tenantId, long? userId, PaginationFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedSalaryConfigsAsync(tenantId, userId, filter, ct);
            return ServiceResult<PagedResultDto<SalaryConfigDto>>.Ok(
                PagedResultDto<SalaryConfigDto>.Create(items.Select(MapSalary).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving salary configurations");

    public Task<ServiceResult<SalaryConfigDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetSalaryConfigByIdAsync(tenantId, id, ct);
            return entity == null
                ? ServiceResult<SalaryConfigDto>.NotFound($"Salary config {id} not found.")
                : ServiceResult<SalaryConfigDto>.Ok(MapSalary(entity));
        }, $"retrieving salary config {id}");

    public Task<ServiceResult<SalaryConfigDto>> CreateAsync(long tenantId, long actorUserId, CreateSalaryConfigRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (!await _repo.UserExistsAsync(tenantId, request.UserId, ct))
                return ServiceResult<SalaryConfigDto>.NotFound($"User {request.UserId} not found.");

            if (await _repo.SalaryConfigExistsForUserAsync(tenantId, request.UserId, ct: ct))
                return ServiceResult<SalaryConfigDto>.Conflict($"A salary configuration already exists for user {request.UserId}.");

            var entity = new SalaryConfig
            {
                TenantId = tenantId,
                UserId = request.UserId,
                SalaryAmount = request.SalaryAmount,
                SalaryType = request.SalaryType,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddSalaryConfigAsync(entity, ct);
            return ServiceResult<SalaryConfigDto>.Created(MapSalary(created), "Salary config created successfully.");
        }, "creating salary config");

    public Task<ServiceResult<SalaryConfigDto>> UpdateAsync(long tenantId, long id, UpdateSalaryConfigRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetSalaryConfigByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<SalaryConfigDto>.NotFound($"Salary config {id} not found.");

            entity.SalaryAmount = request.SalaryAmount;
            entity.SalaryType = request.SalaryType;

            await _repo.UpdateSalaryConfigAsync(entity, ct);
            return ServiceResult<SalaryConfigDto>.Ok(MapSalary(entity), "Salary config updated successfully.");
        }, $"updating salary config {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetSalaryConfigByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Salary config {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateSalaryConfigAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Salary config deleted successfully.");
        }, $"deleting salary config {id}");

    private static SalaryConfigDto MapSalary(SalaryConfig s) => new()
    {
        SalaryConfigId = s.SalaryConfigId,
        TenantId = s.TenantId,
        UserId = s.UserId,
        UserName = s.User?.Name,
        SalaryAmount = s.SalaryAmount,
        SalaryType = s.SalaryType,
        CreatedAt = s.CreatedAt
    };
}

public class ReportService : BaseService, IReportService
{
    private readonly IFinancialRepository _repo;

    public ReportService(IFinancialRepository repo, ILogger<ReportService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<DashboardSummaryDto>> GetDashboardSummaryAsync(long tenantId, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var summary = await _repo.GetDashboardSummaryAsync(tenantId, ct);
            return ServiceResult<DashboardSummaryDto>.Ok(summary);
        }, "generating dashboard summary");

    public Task<ServiceResult<PagedResultDto<FinancialReportRowDto>>> GetFinancialReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate > filter.ToDate)
                return ServiceResult<PagedResultDto<FinancialReportRowDto>>.BadRequest("FromDate cannot be later than ToDate.");

            var report = await _repo.GetFinancialReportAsync(tenantId, filter, ct);
            return ServiceResult<PagedResultDto<FinancialReportRowDto>>.Ok(report);
        }, "generating financial report");

    public Task<ServiceResult<PagedResultDto<VehicleUtilizationReportRowDto>>> GetVehicleUtilizationReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var report = await _repo.GetVehicleUtilizationReportAsync(tenantId, filter, ct);
            return ServiceResult<PagedResultDto<VehicleUtilizationReportRowDto>>.Ok(report);
        }, "generating vehicle utilization report");

    public Task<ServiceResult<PagedResultDto<DriverPayrollReportRowDto>>> GetDriverPayrollReportAsync(long tenantId, ReportFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var report = await _repo.GetDriverPayrollReportAsync(tenantId, filter, ct);
            return ServiceResult<PagedResultDto<DriverPayrollReportRowDto>>.Ok(report);
        }, "generating driver payroll report");
}
