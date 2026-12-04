using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ExpenseRepository> _logger;

    public ExpenseRepository(
        ApplicationDbContext context,
        ILogger<ExpenseRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<(IReadOnlyList<Expense> Items, int TotalCount)> GetPagedAsync(long tenantId, ExpenseFilterDto filter) =>
        ExecuteAsync(async () =>
        {
            var query = ApplyFilter(_context.Expenses.AsNoTracking(), tenantId, filter);

            var totalCount = await query.CountAsync();

            var pageNumber = Math.Max(1, filter.PageNumber);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);

            var items = await query
                .Include(e => e.ExpenseCategory)
                .Include(e => e.Vehicle)
                .OrderByDescending(e => e.ExpenseDate)
                .ThenByDescending(e => e.ExpenseId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ((IReadOnlyList<Expense>)items, totalCount);
        }, nameof(GetPagedAsync), tenantId);

    public Task<Expense?> GetByIdAsync(long tenantId, long expenseId) =>
        ExecuteAsync(
            () => _context.Expenses
                .Include(e => e.ExpenseCategory)
                .Include(e => e.Vehicle)
                .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.ExpenseId == expenseId),
            nameof(GetByIdAsync),
            tenantId);

    public Task<ExpenseSummaryDto> GetSummaryAsync(long tenantId, ExpenseFilterDto filter) =>
        ExecuteAsync(async () =>
        {
            var query = ApplyFilter(_context.Expenses.AsNoTracking(), tenantId, filter);

            var byCategory = await query
                .GroupBy(e => new
                {
                    e.ExpenseCategoryId,
                    CategoryName = e.ExpenseCategory!.CategoryName
                })
                .Select(g => new ExpenseCategorySummaryDto
                {
                    ExpenseCategoryId = g.Key.ExpenseCategoryId,
                    CategoryName = g.Key.CategoryName,
                    TotalAmount = g.Sum(x => x.Amount),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToListAsync();

            return new ExpenseSummaryDto
            {
                TotalAmount = byCategory.Sum(x => x.TotalAmount),
                TotalCount = byCategory.Sum(x => x.Count),
                ByCategory = byCategory
            };
        }, nameof(GetSummaryAsync), tenantId);

    public Task<ExpenseCategory?> GetCategoryAsync(long tenantId, long expenseCategoryId) =>
        ExecuteAsync(
            () => _context.ExpenseCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => (c.TenantId == tenantId || c.TenantId == 0) && c.ExpenseCategoryId == expenseCategoryId),
            nameof(GetCategoryAsync),
            tenantId);

    public Task<bool> VehicleExistsAsync(long tenantId, long vehicleId) =>
        ExecuteAsync(
            () => _context.Vehicles
                .AnyAsync(v => v.TenantId == tenantId && v.VehicleId == vehicleId),
            nameof(VehicleExistsAsync),
            tenantId);

    public Task<VehicleMaintenanceRecord?> GetMaintenanceRecordAsync(long tenantId, long maintenanceRecordId) =>
        ExecuteAsync(
            () => _context.VehicleMaintenanceRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.VehicleMaintenanceRecordId == maintenanceRecordId),
            nameof(GetMaintenanceRecordAsync),
            tenantId);

    public Task<Expense> AddAsync(Expense expense) =>
        ExecuteAsync(async () =>
        {
            await _context.Expenses.AddAsync(expense);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(expense.TenantId, expense.ExpenseId))!;
        }, nameof(AddAsync), expense.TenantId);

    public Task UpdateAsync(Expense expense) =>
        ExecuteAsync(async () =>
        {
            _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();
        }, nameof(UpdateAsync), expense.TenantId);

    public Task DeleteAsync(Expense expense) =>
        ExecuteAsync(async () =>
        {
            if (_context.Entry(expense).State == EntityState.Detached)
            {
                _context.Expenses.Attach(expense);
            }

            expense.IsDelete = true;
            _context.Entry(expense).Property(e => e.IsDelete).IsModified = true;
            await _context.SaveChangesAsync();
        }, nameof(DeleteAsync), expense.TenantId);

    private static IQueryable<Expense> ApplyFilter(IQueryable<Expense> query, long tenantId, ExpenseFilterDto filter)
    {
        query = query.Where(e => e.TenantId == tenantId);

        if (filter.ExpenseCategoryId.HasValue)
        {
            query = query.Where(e => e.ExpenseCategoryId == filter.ExpenseCategoryId.Value);
        }

        if (filter.VehicleId.HasValue)
        {
            query = query.Where(e => e.VehicleId == filter.VehicleId.Value);
        }

        if (filter.VehicleMaintenanceRecordId.HasValue)
        {
            query = query.Where(e => e.VehicleMaintenanceRecordId == filter.VehicleMaintenanceRecordId.Value);
        }

        if (filter.IsForVehicle.HasValue)
        {
            query = query.Where(e => e.IsForVehicle == filter.IsForVehicle.Value);
        }

        if (filter.FromDate.HasValue)
        {
            query = query.Where(e => e.ExpenseDate >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            query = query.Where(e => e.ExpenseDate <= filter.ToDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.PaymentMode))
        {
            var paymentMode = filter.PaymentMode.Trim().ToLower();
            query = query.Where(e => e.PaymentMode.ToLower() == paymentMode);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(e =>
                e.Title.ToLower().Contains(search) ||
                (e.VendorName != null && e.VendorName.ToLower().Contains(search)) ||
                (e.BillNumber != null && e.BillNumber.ToLower().Contains(search)) ||
                (e.Description != null && e.Description.ToLower().Contains(search)));
        }

        return query;
    }

    private async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, string operationName, long tenantId)
    {
        try
        {
            return await operation();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error in ExpenseRepository.{Operation} for TenantId {TenantId}", operationName, tenantId);
            throw;
        }
    }

    private async Task ExecuteAsync(Func<Task> operation, string operationName, long tenantId)
    {
        try
        {
            await operation();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error in ExpenseRepository.{Operation} for TenantId {TenantId}", operationName, tenantId);
            throw;
        }
    }
}
