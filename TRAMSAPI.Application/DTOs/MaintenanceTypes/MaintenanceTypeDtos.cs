using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TRAMSAPI.Application.Serialization;

namespace TRAMSAPI.Application.DTOs.MaintenanceTypes;

public class MaintenanceTypeDto
{
    public long MaintenanceTypeId { get; set; }
    public long TenantId { get; set; }
    public string MaintenanceName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    [JsonConverter(typeof(DateTimeJsonConverter))]
    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }
}

public class CreateMaintenanceTypeRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "TenantId must be a positive number.")]
    public long TenantId { get; set; }

    [Required(ErrorMessage = "MaintenanceName is required.")]
    [MaxLength(100, ErrorMessage = "MaintenanceName cannot exceed 100 characters.")]
    public string MaintenanceName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "CreatedBy must be a positive number.")]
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
