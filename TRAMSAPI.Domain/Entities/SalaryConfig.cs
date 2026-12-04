using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class SalaryConfig : ISoftDeletable
{
    public long SalaryConfigId { get; set; }
    public long UserId { get; set; }
    public decimal SalaryAmount { get; set; }
    public UnitsType SalaryType { get; set; }
    public long TenantId { get; set; }
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }

    // Navigation properties
    public virtual User? User { get; set; }
}
