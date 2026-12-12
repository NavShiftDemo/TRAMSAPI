using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs.Financials;

public class AccountNumberDto
{
    public long AccountId { get; set; }
    public long TenantId { get; set; }
    public long UserId { get; set; }
    public string? UserName { get; set; }
    public string AccountNo { get; set; } = string.Empty;
    public int Nonencrypted { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string IFSC { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class IfscLookupDto
{
    public string Ifsc { get; set; } = string.Empty;
    public string Bank { get; set; } = string.Empty;
    public string Branch { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? District { get; set; }
    public string? State { get; set; }
    public string? Address { get; set; }
}

public class CreateAccountNumberRequest
{
    public long TenantId { get; set; }

    [Range(1, long.MaxValue)]
    public long UserId { get; set; }

    [Required, RegularExpression(@"^\d{6,20}$", ErrorMessage = "Enter a valid account number (6-20 digits).")]
    public string AccountNo { get; set; } = string.Empty;

    public int? Nonencrypted { get; set; }

    [Required, MaxLength(100)]
    public string BankName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string IFSC { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string BranchName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string MobileNumber { get; set; } = string.Empty;
}

public class UpdateAccountNumberRequest
{
    [RegularExpression(@"^\d{6,20}$", ErrorMessage = "Enter a valid account number (6-20 digits).")]
    public string? AccountNo { get; set; }

    public int? Nonencrypted { get; set; }

    [Required, MaxLength(100)]
    public string BankName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string IFSC { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string BranchName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string MobileNumber { get; set; } = string.Empty;
}

public class AmountTallyFilterDto : PaginationFilterDto
{
    public long? UserId { get; set; }
    public TransactionType? TransactionType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class AmountTallyDto
{
    public long AmountTallyId { get; set; }
    public long TenantId { get; set; }
    public long UserId { get; set; }
    public string? UserName { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string TransactionTypeLabel => TransactionType.ToString();
    public decimal? Incentive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAmountTallyRequest
{
    public long TenantId { get; set; }

    [Range(1, long.MaxValue)]
    public long UserId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal Amount { get; set; }

    public TransactionType TransactionType { get; set; } = TransactionType.Salary;

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? Incentive { get; set; }
}

public class UpdateAmountTallyRequest
{
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal Amount { get; set; }

    public TransactionType TransactionType { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? Incentive { get; set; }
}

public class SalaryConfigDto
{
    public long SalaryConfigId { get; set; }
    public long TenantId { get; set; }
    public long UserId { get; set; }
    public string? UserName { get; set; }
    public decimal SalaryAmount { get; set; }
    public UnitsType SalaryType { get; set; }
    public string SalaryTypeLabel => SalaryType.ToString();
    public DateTime CreatedAt { get; set; }
}

public class CreateSalaryConfigRequest
{
    public long TenantId { get; set; }

    [Range(1, long.MaxValue)]
    public long UserId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal SalaryAmount { get; set; }

    public UnitsType SalaryType { get; set; } = UnitsType.Days;
}

public class UpdateSalaryConfigRequest
{
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal SalaryAmount { get; set; }

    public UnitsType SalaryType { get; set; }
}

public class ReportFilterDto : PaginationFilterDto
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
}

public class DashboardSummaryDto
{
    public int TotalVehicles { get; set; }
    public int ActiveDrivers { get; set; }
    public int TotalJobs { get; set; }
    public decimal TotalJobRevenue { get; set; }
    public decimal TotalCollectedPayments { get; set; }
    public decimal PendingReceivables { get; set; }
    public decimal TotalExpenses { get; set; }
    public int MaintenanceRecordsCount { get; set; }
    public decimal NetOperatingBalance { get; set; }
}

public class FinancialReportRowDto
{
    public string JobKey { get; set; } = string.Empty;
    public DateTime JobDate { get; set; }
    public string? VehicleNumber { get; set; }
    public string? DriverName { get; set; }
    public decimal JobAmount { get; set; }
    public decimal WaitingCharges { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string SettlementStatus { get; set; } = "Pending";
}

public class VehicleUtilizationReportRowDto
{
    public long VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string? ModelName { get; set; }
    public int JobsCount { get; set; }
    public decimal TotalJobRevenue { get; set; }
    public decimal TotalExpenses { get; set; }
    public int MaintenanceCount { get; set; }
    public decimal NetProfit { get; set; }
}

public class DriverPayrollReportRowDto
{
    public long UserId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;
    public decimal? ConfiguredSalary { get; set; }
    public string? SalaryType { get; set; }
    public int CompletedJobs { get; set; }
    public decimal TotalPaidSalaryAndBonuses { get; set; }
    public decimal TotalIncentives { get; set; }
    public decimal TotalDeductions { get; set; }
}
