using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class VehicleCategory : ISoftDeletable
{
    public long VehicleCategoryId { get; set; }
    public long TenantId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; } = VehicleMasterStatus.Active;
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long CreatedBy { get; set; }

    // Navigation properties
    public virtual ICollection<VehicleType> VehicleTypes { get; set; } = new List<VehicleType>();
}
