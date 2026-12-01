using TRAMSAPI.Domain.Common;

namespace TRAMSAPI.Domain.Entities;

public class MaintenanceType : ISoftDeletable
{
    public long MaintenanceTypeId { get; set; }
    public long TenantId { get; set; }
    public string MaintenanceName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDelete { get; set; } = false;
    public long CreatedBy { get; set; }

    // Navigation properties
    public virtual ICollection<VehicleMaintenanceRecord> MaintenanceRecords { get; set; } = new List<VehicleMaintenanceRecord>();
}
