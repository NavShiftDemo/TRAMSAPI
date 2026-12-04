using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs.Implements;

public class ImplementationMasterDto
{
    public long ImplementationMasterId { get; set; }
    public long TenantId { get; set; }
    public bool IsGlobal => TenantId == 0;
    public long? VehicleCategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string ImplementationName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
}

public class CreateImplementationMasterRequest
{
    public long? TenantId { get; set; }
    public long? VehicleCategoryId { get; set; }

    [Required, MaxLength(150)]
    public string ImplementationName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateImplementationMasterRequest
{
    public long? VehicleCategoryId { get; set; }

    [Required, MaxLength(150)]
    public string ImplementationName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class ImplementAssetFilterDto : PaginationFilterDto
{
    public long? ImplementMasterId { get; set; }
    public Status? Status { get; set; }
    public OwnerShipType? OwnershipType { get; set; }
}

public class ImplementAssetDto
{
    public long ImplementAssetId { get; set; }
    public long TenantId { get; set; }
    public long? ImplementMasterId { get; set; }
    public string? ImplementationName { get; set; }
    public string ImplementCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public OwnerShipType OwnershipType { get; set; }
    public string OwnershipTypeLabel => OwnershipType.ToString();
    public Status Status { get; set; }
    public string StatusLabel => Status.ToString();
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
}

public class CreateImplementAssetRequest
{
    public long TenantId { get; set; }
    public long? ImplementMasterId { get; set; }

    [Required, MaxLength(50)]
    public string ImplementCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Name { get; set; }

    public OwnerShipType OwnershipType { get; set; } = OwnerShipType.Own;
    public Status Status { get; set; } = Status.Active;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}

public class UpdateImplementAssetRequest
{
    public long? ImplementMasterId { get; set; }

    [Required, MaxLength(50)]
    public string ImplementCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Name { get; set; }

    public OwnerShipType OwnershipType { get; set; } = OwnerShipType.Own;
    public Status Status { get; set; } = Status.Active;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}
