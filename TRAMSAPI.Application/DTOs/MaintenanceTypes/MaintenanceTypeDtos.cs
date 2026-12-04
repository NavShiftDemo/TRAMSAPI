using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TRAMSAPI.Application.Serialization;

namespace TRAMSAPI.Application.DTOs.MaintenanceTypes;

public class MaintenanceTypeDto
{
    public long MaintenanceTypeId { get; set; }
    public long TenantId { get; set; }
    public bool IsGlobal => TenantId == 0;
    public string MaintenanceName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    [JsonConverter(typeof(DateTimeJsonConverter))]
    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }
}

public class CreateMaintenanceTypeRequest
{
    public long? TenantId { get; set; }

    [Required(ErrorMessage = "MaintenanceName is required.")]
    [MaxLength(100, ErrorMessage = "MaintenanceName cannot exceed 100 characters.")]
    public string MaintenanceName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public long CreatedBy { get; set; }
}

public class UpdateMaintenanceTypeRequest
{
    [Required(ErrorMessage = "MaintenanceName is required.")]
    [MaxLength(100, ErrorMessage = "MaintenanceName cannot exceed 100 characters.")]
    public string MaintenanceName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
