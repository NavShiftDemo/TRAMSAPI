using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Financials;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories;

public class FinancialRepository : IFinancialRepository
{
    private readonly ApplicationDbContext _context;

    public FinancialRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // ── AccountNumbers ────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<AccountNumber> Items, int TotalCount)> GetPagedAccountsAsync(
        long tenantId,
        long? userId,
        PaginationFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.AccountNumbers
            .AsNoTracking()
            .Include(a => a.User)
            .Where(a => a.TenantId == tenantId);

        if (userId.HasValue)
            query = query.Where(a => a.UserId == userId.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(a =>
                a.Nonencrypted.ToString().Contains(s) ||
                a.BankName.ToLower().Contains(s) ||
                a.IFSC.ToLower().Contains(s) ||
                (a.User != null && a.User.Name.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<AccountNumber?> GetAccountByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.AccountNumbers
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.AccountId == id, ct);

    public async Task<AccountNumber> AddAccountAsync(AccountNumber entity, CancellationToken ct = default)
    {
        await _context.AccountNumbers.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetAccountByIdAsync(entity.TenantId, entity.AccountId, ct))!;
    }

    public async Task UpdateAccountAsync(AccountNumber entity, CancellationToken ct = default)
    {
        _context.AccountNumbers.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    // ── AmountTallies ─────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<AmountTally> Items, int TotalCount)> GetPagedTalliesAsync(
        long tenantId,
        AmountTallyFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.AmountTallies
            .AsNoTracking()
            .Include(t => t.User)
            .Where(t => t.TenantId == tenantId);

        if (filter.UserId.HasValue)
            query = query.Where(t => t.UserId == filter.UserId.Value);

        if (filter.TransactionType.HasValue)
            query = query.Where(t => t.TransactionType == filter.TransactionType.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(t => t.CreatedAt >= DateTime.SpecifyKind(filter.FromDate.Value, DateTimeKind.Utc));

        if (filter.ToDate.HasValue)
            query = query.Where(t => t.CreatedAt <= DateTime.SpecifyKind(filter.ToDate.Value, DateTimeKind.Utc));

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(t => t.User != null && (t.User.Name.ToLower().Contains(s) || t.User.PhoneNo.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<AmountTally?> GetTallyByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.AmountTallies
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.AmountTallyId == id, ct);

    public async Task<AmountTally> AddTallyAsync(AmountTally entity, CancellationToken ct = default)
    {
        await _context.AmountTallies.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetTallyByIdAsync(entity.TenantId, entity.AmountTallyId, ct))!;
    }

    public async Task UpdateTallyAsync(AmountTally entity, CancellationToken ct = default)
    {
        _context.AmountTallies.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    // ── SalaryConfigs ─────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<SalaryConfig> Items, int TotalCount)> GetPagedSalaryConfigsAsync(
        long tenantId,
        long? userId,
        PaginationFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.SalaryConfigs
            .AsNoTracking()
            .Include(s => s.User)
            .Where(s => s.TenantId == tenantId);

        if (userId.HasValue)
            query = query.Where(s => s.UserId == userId.Value);

        if (filter.NormalizedSearch is { } search)
        {
            query = query.Where(s => s.User != null && s.User.Name.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<SalaryConfig?> GetSalaryConfigByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.SalaryConfigs
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.SalaryConfigId == id, ct);

    public Task<bool> SalaryConfigExistsForUserAsync(long tenantId, long userId, long? excludeId = null, CancellationToken ct = default) =>
        _context.SalaryConfigs.AnyAsync(s =>
            s.TenantId == tenantId &&
            s.UserId == userId &&
            (!excludeId.HasValue || s.SalaryConfigId != excludeId.Value), ct);

    public async Task<SalaryConfig> AddSalaryConfigAsync(SalaryConfig entity, CancellationToken ct = default)
    {
        await _context.SalaryConfigs.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetSalaryConfigByIdAsync(entity.TenantId, entity.SalaryConfigId, ct))!;
    }

    public async Task UpdateSalaryConfigAsync(SalaryConfig entity, CancellationToken ct = default)
    {
        _context.SalaryConfigs.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public Task<bool> UserExistsAsync(long tenantId, long userId, CancellationToken ct = default) =>
        _context.Users.AnyAsync(u => u.TenantId == tenantId && u.UserId == userId, ct);

    // ── Reports ───────────────────────────────────────────────────────────────
    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(long tenantId, CancellationToken ct = default)
    {
        var totalVehicles = await _context.Vehicles.CountAsync(v => v.TenantId == tenantId, ct);
        var activeDrivers = await _context.DriverOperatorDetails.CountAsync(d => d.TenantId == tenantId && d.IsActive, ct);
        var totalJobs = await _context.Jobs.CountAsync(j => j.TenantId == tenantId, ct);
        var totalJobAmount = await _context.Jobs.Where(j => j.TenantId == tenantId).SumAsync(j => (decimal?)j.TotalAmount, ct) ?? 0m;
        var waitingAmount = await _context.AdditionalJobs.Where(a => a.TenantId == tenantId).SumAsync(a => (decimal?)a.Amount, ct) ?? 0m;
        var totalCollected = await _context.JobPayments.Where(p => p.TenantId == tenantId).SumAsync(p => (decimal?)p.CollectedAmount, ct) ?? 0m;
        var totalDiscount = await _context.JobPayments.Where(p => p.TenantId == tenantId).SumAsync(p => p.Discount ?? 0m, ct);
        var totalExpenses = await _context.Expenses.Where(e => e.TenantId == tenantId).SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;
        var maintenanceCount = await _context.VehicleMaintenanceRecords.CountAsync(m => m.TenantId == tenantId, ct);

        var totalRevenue = totalJobAmount + waitingAmount;
        var pending = Math.Max(0m, totalRevenue - totalCollected - totalDiscount);

        return new DashboardSummaryDto
        {
            TotalVehicles = totalVehicles,
            ActiveDrivers = activeDrivers,
            TotalJobs = totalJobs,
            TotalJobRevenue = totalRevenue,
            TotalCollectedPayments = totalCollected,
            PendingReceivables = pending,
            TotalExpenses = totalExpenses,
            MaintenanceRecordsCount = maintenanceCount,
            NetOperatingBalance = totalCollected - totalExpenses
        };
    }

    public async Task<PagedResultDto<FinancialReportRowDto>> GetFinancialReportAsync(
        long tenantId,
        ReportFilterDto filter,
        CancellationToken ct = default)
    {
        var jobsQuery = _context.Jobs
            .AsNoTracking()
            .Include(j => j.Vehicle)
            .Include(j => j.Driver)
            .Include(j => j.AdditionalJobs)
            .Where(j => j.TenantId == tenantId);

        if (filter.FromDate.HasValue)
        {
            var fromDt = DateTime.SpecifyKind(filter.FromDate.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
            jobsQuery = jobsQuery.Where(j => j.CreatedAt >= fromDt);
        }

        if (filter.ToDate.HasValue)
        {
            var toDt = DateTime.SpecifyKind(filter.ToDate.Value.ToDateTime(TimeOnly.MaxValue), DateTimeKind.Utc);
            jobsQuery = jobsQuery.Where(j => j.CreatedAt <= toDt);
        }

        if (filter.NormalizedSearch is { } s)
        {
            jobsQuery = jobsQuery.Where(j =>
                j.JobKey.ToLower().Contains(s) ||
                (j.Vehicle != null && j.Vehicle.VehicleNumber.ToLower().Contains(s)) ||
                (j.Driver != null && j.Driver.Name.ToLower().Contains(s)));
        }

        var totalCount = await jobsQuery.CountAsync(ct);
        var pagedJobs = await jobsQuery
            .OrderByDescending(j => j.CreatedAt)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        var jobKeys = pagedJobs.Select(j => j.JobKey).ToList();
        var paymentsByKey = (await _context.JobPayments
                .AsNoTracking()
                .Where(p => p.TenantId == tenantId && jobKeys.Contains(p.JobKey))
                .ToListAsync(ct))
            .GroupBy(p => p.JobKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var rows = pagedJobs.Select(j =>
        {
            var waiting = j.AdditionalJobs.Sum(a => a.Amount);
            var jobPayments = paymentsByKey.TryGetValue(j.JobKey, out var list) ? list : new List<JobPayment>();
            var collected = jobPayments.Sum(p => p.CollectedAmount);
            var discount = jobPayments.Sum(p => p.Discount ?? 0m);
            var gross = j.TotalAmount + waiting;
            var balance = Math.Max(0m, gross - collected - discount);

            var status = jobPayments.Any(p => p.SettlementStatus == SettlementType.Fully_Paid) || (gross > 0 && balance == 0)
                ? "Fully Paid"
                : collected > 0
                    ? "Partially Paid"
                    : "Pending";

            return new FinancialReportRowDto
            {
                JobKey = j.JobKey,
                JobDate = j.CreatedAt,
                VehicleNumber = j.Vehicle?.VehicleNumber,
                DriverName = j.Driver?.Name,
                JobAmount = j.TotalAmount,
                WaitingCharges = waiting,
                CollectedAmount = collected,
                Discount = discount,
                BalanceAmount = balance,
                SettlementStatus = status
            };
        }).ToList();

        return PagedResultDto<FinancialReportRowDto>.Create(rows, totalCount, filter.NormalizedPageNumber, filter.NormalizedPageSize);
    }

    public async Task<PagedResultDto<VehicleUtilizationReportRowDto>> GetVehicleUtilizationReportAsync(
        long tenantId,
        ReportFilterDto filter,
        CancellationToken ct = default)
    {
        var vehicleQuery = _context.Vehicles
            .AsNoTracking()
            .Where(v => v.TenantId == tenantId);

        if (filter.NormalizedSearch is { } s)
        {
            vehicleQuery = vehicleQuery.Where(v =>
                v.VehicleNumber.ToLower().Contains(s) ||
                (v.ModelName != null && v.ModelName.ToLower().Contains(s)));
        }

        var totalCount = await vehicleQuery.CountAsync(ct);
        var pagedVehicles = await vehicleQuery
            .OrderBy(v => v.VehicleNumber)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        var vehicleIds = pagedVehicles.Select(v => v.VehicleId).ToList();

        var jobsByVehicle = (await _context.Jobs
                .AsNoTracking()
                .Where(j => j.TenantId == tenantId && vehicleIds.Contains(j.VehicleId))
                .GroupBy(j => j.VehicleId)
                .Select(g => new { VehicleId = g.Key, Count = g.Count(), Revenue = g.Sum(x => x.TotalAmount) })
                .ToListAsync(ct))
            .ToDictionary(x => x.VehicleId);

        var expensesByVehicle = (await _context.Expenses
                .AsNoTracking()
                .Where(e => e.TenantId == tenantId && e.VehicleId.HasValue && vehicleIds.Contains(e.VehicleId.Value))
                .GroupBy(e => e.VehicleId!.Value)
                .Select(g => new { VehicleId = g.Key, Total = g.Sum(x => x.Amount) })
                .ToListAsync(ct))
            .ToDictionary(x => x.VehicleId, x => x.Total);

        var maintByVehicle = (await _context.VehicleMaintenanceRecords
                .AsNoTracking()
                .Where(m => m.TenantId == tenantId && vehicleIds.Contains(m.VehicleId))
                .GroupBy(m => m.VehicleId)
                .Select(g => new { VehicleId = g.Key, Count = g.Count() })
                .ToListAsync(ct))
            .ToDictionary(x => x.VehicleId, x => x.Count);

        var rows = pagedVehicles.Select(v =>
        {
            var rev = jobsByVehicle.TryGetValue(v.VehicleId, out var j) ? j.Revenue : 0m;
            var jCount = jobsByVehicle.TryGetValue(v.VehicleId, out j) ? j.Count : 0;
            var exp = expensesByVehicle.TryGetValue(v.VehicleId, out var e) ? e : 0m;
            var mCount = maintByVehicle.TryGetValue(v.VehicleId, out var m) ? m : 0;

            return new VehicleUtilizationReportRowDto
            {
                VehicleId = v.VehicleId,
                VehicleNumber = v.VehicleNumber,
                ModelName = v.ModelName,
                JobsCount = jCount,
                TotalJobRevenue = rev,
                TotalExpenses = exp,
                MaintenanceCount = mCount,
                NetProfit = rev - exp
            };
        }).ToList();

        return PagedResultDto<VehicleUtilizationReportRowDto>.Create(rows, totalCount, filter.NormalizedPageNumber, filter.NormalizedPageSize);
    }

    public async Task<PagedResultDto<DriverPayrollReportRowDto>> GetDriverPayrollReportAsync(
        long tenantId,
        ReportFilterDto filter,
        CancellationToken ct = default)
    {
        var driversQuery = _context.DriverOperatorDetails
            .AsNoTracking()
            .Include(d => d.User)
            .Where(d => d.TenantId == tenantId && d.User != null);

        if (filter.NormalizedSearch is { } s)
        {
            driversQuery = driversQuery.Where(d =>
                d.User!.Name.ToLower().Contains(s) ||
                d.User!.PhoneNo.ToLower().Contains(s));
        }

        var totalCount = await driversQuery.CountAsync(ct);
        var pagedDrivers = await driversQuery
            .OrderBy(d => d.User!.Name)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        var userIds = pagedDrivers.Select(d => d.UserId).ToList();

        var salaryByUser = (await _context.SalaryConfigs
                .AsNoTracking()
                .Where(sc => sc.TenantId == tenantId && userIds.Contains(sc.UserId))
                .ToListAsync(ct))
            .GroupBy(sc => sc.UserId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CreatedAt).First());

        var jobCountByDriver = (await _context.Jobs
                .AsNoTracking()
                .Where(j => j.TenantId == tenantId && userIds.Contains(j.DriverId))
                .GroupBy(j => j.DriverId)
                .Select(g => new { DriverId = g.Key, Count = g.Count() })
                .ToListAsync(ct))
            .ToDictionary(x => x.DriverId, x => x.Count);

        var talliesByUser = (await _context.AmountTallies
                .AsNoTracking()
                .Where(t => t.TenantId == tenantId && userIds.Contains(t.UserId))
                .ToListAsync(ct))
            .GroupBy(t => t.UserId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var rows = pagedDrivers.Select(d =>
        {
            salaryByUser.TryGetValue(d.UserId, out var sc);
            jobCountByDriver.TryGetValue(d.UserId, out var jCount);
            talliesByUser.TryGetValue(d.UserId, out var tallies);

            var credits = tallies?
                .Where(t => t.TransactionType is TransactionType.Salary or TransactionType.Bonus)
                .Sum(t => t.Amount) ?? 0m;

            var incentives = tallies?.Sum(t => t.Incentive ?? 0m) ?? 0m;
            var fines = tallies?
                .Where(t => t.TransactionType is TransactionType.Fine or TransactionType.Withdrawal)
                .Sum(t => t.Amount) ?? 0m;

            return new DriverPayrollReportRowDto
            {
                UserId = d.UserId,
                DriverName = d.User?.Name ?? string.Empty,
                PhoneNo = d.User?.PhoneNo ?? string.Empty,
                ConfiguredSalary = sc?.SalaryAmount,
                SalaryType = sc?.SalaryType.ToString(),
                CompletedJobs = jCount,
                TotalPaidSalaryAndBonuses = credits,
                TotalIncentives = incentives,
                TotalDeductions = fines
            };
        }).ToList();

        return PagedResultDto<DriverPayrollReportRowDto>.Create(rows, totalCount, filter.NormalizedPageNumber, filter.NormalizedPageSize);
    }
}
