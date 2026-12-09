using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Operations;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories;

public class OperationsRepository : IOperationsRepository
{
    private readonly ApplicationDbContext _context;

    public OperationsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // ── RateCards ─────────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<RateCard> Items, int TotalCount)> GetPagedRateCardsAsync(
        long tenantId,
        RateCardFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.RateCards
            .AsNoTracking()
            .Include(r => r.Vehicle)
            .Include(r => r.ImplementAsset)
            .Where(r => r.TenantId == tenantId);

        if (filter.VehicleId.HasValue)
            query = query.Where(r => r.VehicleId == filter.VehicleId.Value);

        if (filter.ImplementAssetId.HasValue)
            query = query.Where(r => r.ImplementAssetId == filter.ImplementAssetId.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(r =>
                (r.Description != null && r.Description.ToLower().Contains(s)) ||
                (r.Vehicle != null && r.Vehicle.VehicleNumber.ToLower().Contains(s)) ||
                (r.ImplementAsset != null && r.ImplementAsset.ImplementCode.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<RateCard?> GetRateCardByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.RateCards
            .Include(r => r.Vehicle)
            .Include(r => r.ImplementAsset)
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.RateCardId == id, ct);

    public async Task<RateCard> AddRateCardAsync(RateCard entity, CancellationToken ct = default)
    {
        await _context.RateCards.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetRateCardByIdAsync(entity.TenantId, entity.RateCardId, ct))!;
    }

    public async Task UpdateRateCardAsync(RateCard entity, CancellationToken ct = default)
    {
        _context.RateCards.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    // ── Jobs ──────────────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<Job> Items, int TotalCount)> GetPagedJobsAsync(
        long tenantId,
        JobFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.Jobs
            .AsNoTracking()
            .Include(j => j.Vehicle)
            .Include(j => j.Driver)
            .Include(j => j.AdditionalJobs)
            .Where(j => j.TenantId == tenantId);

        if (filter.VehicleId.HasValue)
            query = query.Where(j => j.VehicleId == filter.VehicleId.Value);

        if (filter.DriverId.HasValue)
            query = query.Where(j => j.DriverId == filter.DriverId.Value);

        if (filter.CustomerId.HasValue)
            query = query.Where(j => j.CustomerId == filter.CustomerId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(j => j.CreatedAt >= DateTime.SpecifyKind(filter.FromDate.Value, DateTimeKind.Utc));

        if (filter.ToDate.HasValue)
            query = query.Where(j => j.CreatedAt <= DateTime.SpecifyKind(filter.ToDate.Value, DateTimeKind.Utc));

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(j =>
                j.JobKey.ToLower().Contains(s) ||
                (j.Vehicle != null && j.Vehicle.VehicleNumber.ToLower().Contains(s)) ||
                (j.Driver != null && j.Driver.Name.ToLower().Contains(s)) ||
                _context.Users.Any(u =>
                    u.TenantId == tenantId &&
                    u.UserId == j.CustomerId &&
                    u.Name.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(j => j.CreatedAt)
            .ThenByDescending(j => j.JobId)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<Job?> GetJobByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.Jobs
            .Include(j => j.Vehicle)
            .Include(j => j.Driver)
            .Include(j => j.AdditionalJobs)
            .FirstOrDefaultAsync(j => j.TenantId == tenantId && j.JobId == id, ct);

    public Task<bool> JobKeyExistsAsync(long tenantId, string jobKey, long? excludeJobId = null, CancellationToken ct = default)
    {
        var norm = jobKey.Trim().ToUpperInvariant();
        return _context.Jobs.AnyAsync(j =>
            j.TenantId == tenantId &&
            j.JobKey.ToUpper() == norm &&
            (!excludeJobId.HasValue || j.JobId != excludeJobId.Value), ct);
    }

    public async Task<Job> AddJobAsync(Job entity, CancellationToken ct = default)
    {
        await _context.Jobs.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetJobByIdAsync(entity.TenantId, entity.JobId, ct))!;
    }

    public async Task UpdateJobAsync(Job entity, CancellationToken ct = default)
    {
        _context.Jobs.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    // ── AdditionalJobs ────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<AdditionalJob> Items, int TotalCount)> GetPagedAdditionalJobsAsync(
        long tenantId,
        long? jobId,
        PaginationFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.AdditionalJobs
            .AsNoTracking()
            .Include(a => a.Job)
            .Where(a => a.TenantId == tenantId);

        if (jobId.HasValue)
            query = query.Where(a => a.JobId == jobId.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(a =>
                (a.Reason != null && a.Reason.ToLower().Contains(s)) ||
                (a.Job != null && a.Job.JobKey.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(a => a.WaitingStartTime)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<AdditionalJob?> GetAdditionalJobByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.AdditionalJobs
            .Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.WaitingId == id, ct);

    public async Task<AdditionalJob> AddAdditionalJobAsync(AdditionalJob entity, CancellationToken ct = default)
    {
        await _context.AdditionalJobs.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetAdditionalJobByIdAsync(entity.TenantId, entity.WaitingId, ct))!;
    }

    public async Task UpdateAdditionalJobAsync(AdditionalJob entity, CancellationToken ct = default)
    {
        _context.AdditionalJobs.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    // ── JobPayments ───────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<JobPayment> Items, int TotalCount)> GetPagedJobPaymentsAsync(
        long tenantId,
        JobPaymentFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.JobPayments
            .AsNoTracking()
            .Where(p => p.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(filter.JobKey))
        {
            var jk = filter.JobKey.Trim().ToUpperInvariant();
            query = query.Where(p => p.JobKey.ToUpper() == jk);
        }

        if (filter.SettlementStatus.HasValue)
            query = query.Where(p => p.SettlementStatus == filter.SettlementStatus.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(p =>
                p.JobKey.ToLower().Contains(s) ||
                (p.PaymentType != null && p.PaymentType.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<JobPayment?> GetJobPaymentByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.JobPayments.FirstOrDefaultAsync(p => p.TenantId == tenantId && p.JobPaymentId == id, ct);

    public async Task<JobPayment> AddJobPaymentAsync(JobPayment entity, CancellationToken ct = default)
    {
        await _context.JobPayments.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateJobPaymentAsync(JobPayment entity, CancellationToken ct = default)
    {
        _context.JobPayments.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<(IReadOnlyList<User> Items, int TotalCount)> GetPagedCustomersAsync(
        long tenantId,
        PaginationFilterDto filter,
        CancellationToken ct = default)
    {
        var query = ActiveCustomersQuery(tenantId);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(u =>
                u.Name.ToLower().Contains(s) ||
                (u.Email != null && u.Email.ToLower().Contains(s)) ||
                u.PhoneNo.ToLower().Contains(s));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(u => u.Name)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<Dictionary<long, string>> GetCustomerNamesAsync(
        long tenantId,
        IReadOnlyCollection<long> customerIds,
        CancellationToken ct = default)
    {
        if (customerIds.Count == 0)
            return new Dictionary<long, string>();

        var distinctIds = customerIds.Distinct().ToList();
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.TenantId == tenantId && distinctIds.Contains(u.UserId))
            .ToDictionaryAsync(u => u.UserId, u => u.Name, ct);
    }

    public Task<bool> VehicleExistsAsync(long tenantId, long vehicleId, CancellationToken ct = default) =>
        _context.Vehicles.AnyAsync(v => v.TenantId == tenantId && v.VehicleId == vehicleId, ct);

    public Task<bool> ImplementAssetExistsAsync(long tenantId, long implementAssetId, CancellationToken ct = default) =>
        _context.ImplementAssets.AnyAsync(i => i.TenantId == tenantId && i.ImplementAssetId == implementAssetId, ct);

    public Task<bool> UserExistsAsync(long tenantId, long userId, CancellationToken ct = default) =>
        _context.Users.AnyAsync(u => u.TenantId == tenantId && u.UserId == userId, ct);

    public Task<bool> CustomerExistsAsync(long tenantId, long customerId, CancellationToken ct = default) =>
        ActiveCustomersQuery(tenantId).AnyAsync(u => u.UserId == customerId, ct);

    private IQueryable<User> ActiveCustomersQuery(long tenantId) =>
        _context.Users
            .AsNoTracking()
            .Where(u => u.TenantId == tenantId &&
                        u.IsActive &&
                        u.UserRoleMappings.Any(m =>
                            m.TenantId == tenantId &&
                            m.IsActive &&
                            m.Role != null &&
                            m.Role.IsActive &&
                            (m.Role.RoleName.ToLower().Contains("customer") ||
                             m.Role.RoleName.ToLower().Contains("client"))));
}
