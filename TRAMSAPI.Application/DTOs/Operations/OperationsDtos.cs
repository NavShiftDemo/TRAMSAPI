using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs.Operations;

public class RateCardFilterDto : PaginationFilterDto
{
    public long? VehicleId { get; set; }
    public long? ImplementAssetId { get; set; }
}

public class RateCardDto
{
    public long RateCardId { get; set; }
    public long TenantId { get; set; }
    public long? VehicleId { get; set; }
    public string? VehicleNumber { get; set; }
    public long? ImplementAssetId { get; set; }
    public string? ImplementCode { get; set; }
    public string? ImplementName { get; set; }
    public UnitsType CalculationType_1 { get; set; }
    public string CalculationType1Label => CalculationType_1.ToString();
    public UnitsType? CalculationType_2 { get; set; }
    public string? CalculationType2Label => CalculationType_2?.ToString();
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public decimal? WaitingTimeCharge { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

internal static class RateCardTargetValidation
{
    public static IEnumerable<ValidationResult> Validate(long? vehicleId, long? implementAssetId)
    {
        if (!vehicleId.HasValue && !implementAssetId.HasValue)
        {
            yield return new ValidationResult(
                "Select either a Vehicle or an Implement Asset.",
                new[] { nameof(CreateRateCardRequest.VehicleId), nameof(CreateRateCardRequest.ImplementAssetId) });
        }

        if (vehicleId.HasValue && implementAssetId.HasValue)
        {
            yield return new ValidationResult(
                "A Rate Card applies either to a Vehicle or to an Implement Asset, not both.",
                new[] { nameof(CreateRateCardRequest.VehicleId), nameof(CreateRateCardRequest.ImplementAssetId) });
        }

        if (vehicleId is <= 0)
        {
            yield return new ValidationResult(
                "VehicleId must be greater than 0.",
                new[] { nameof(CreateRateCardRequest.VehicleId) });
        }

        if (implementAssetId is <= 0)
        {
            yield return new ValidationResult(
                "ImplementAssetId must be greater than 0.",
                new[] { nameof(CreateRateCardRequest.ImplementAssetId) });
        }
    }
}

public class CreateRateCardRequest : IValidatableObject
{
    public long TenantId { get; set; }

    [Range(1, long.MaxValue)]
    public long? VehicleId { get; set; }

    [Range(1, long.MaxValue)]
    public long? ImplementAssetId { get; set; }
    public UnitsType CalculationType_1 { get; set; } = UnitsType.Hours;
    public UnitsType? CalculationType_2 { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? WaitingTimeCharge { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        RateCardTargetValidation.Validate(VehicleId, ImplementAssetId);
}

public class UpdateRateCardRequest : IValidatableObject
{
    [Range(1, long.MaxValue)]
    public long? VehicleId { get; set; }

    [Range(1, long.MaxValue)]
    public long? ImplementAssetId { get; set; }
    public UnitsType CalculationType_1 { get; set; } = UnitsType.Hours;
    public UnitsType? CalculationType_2 { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? WaitingTimeCharge { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        RateCardTargetValidation.Validate(VehicleId, ImplementAssetId);
}

public class JobFilterDto : PaginationFilterDto
{
    public long? VehicleId { get; set; }
    public long? ImplementAssetId { get; set; }
    public long? DriverId { get; set; }
    public long? CustomerId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class JobDto
{
    public long JobId { get; set; }
    public long TenantId { get; set; }
    public long VehicleId { get; set; }
    public string? VehicleNumber { get; set; }
    public long? ImplementAssetId { get; set; }
    public string? ImplementCode { get; set; }
    public string? ImplementName { get; set; }
    public long? RateCardId { get; set; }
    public decimal? RateCardAmount { get; set; }
    public UnitsType? UnitType { get; set; }
    public string? UnitTypeLabel => UnitType?.ToString();
    public long DriverId { get; set; }
    public string? DriverName { get; set; }
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public decimal From { get; set; }
    public decimal? To { get; set; }
    public int? AdditionalDetails { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal WaitingTotalAmount { get; set; }
    public string JobKey { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class JobImplementOptionDto
{
    public long ImplementAssetId { get; set; }
    public string ImplementCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public long? ImplementMasterId { get; set; }
    public string? ImplementationName { get; set; }
    public Status Status { get; set; }
    public string StatusLabel => Status.ToString();
}

public class JobVehicleSetupDto
{
    public long VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public long VehicleTypeId { get; set; }
    public bool IsImplement { get; set; }
    public decimal? CurrentKilometers { get; set; }
    public decimal? LastEndReading { get; set; }
    public long? SelectedImplementAssetId { get; set; }
    public IReadOnlyList<JobImplementOptionDto> Implements { get; set; } = Array.Empty<JobImplementOptionDto>();
    public IReadOnlyList<RateCardDto> RateCards { get; set; } = Array.Empty<RateCardDto>();
}

public class CustomerDropdownDto
{
    public long UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PhoneNo { get; set; } = string.Empty;
}

public class CreateJobRequest
{
    public long TenantId { get; set; }

    [Range(1, long.MaxValue)]
    public long VehicleId { get; set; }

    [Range(1, long.MaxValue)]
    public long? ImplementAssetId { get; set; }

    [Range(1, long.MaxValue)]
    public long? RateCardId { get; set; }

    public UnitsType? UnitType { get; set; }

    [Range(1, long.MaxValue)]
    public long DriverId { get; set; }

    [Range(1, long.MaxValue)]
    public long CustomerId { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal From { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? To { get; set; }

    public int? AdditionalDetails { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal TotalAmount { get; set; }
}

public class UpdateJobRequest
{
    [Range(1, long.MaxValue)]
    public long VehicleId { get; set; }

    [Range(1, long.MaxValue)]
    public long? ImplementAssetId { get; set; }

    [Range(1, long.MaxValue)]
    public long? RateCardId { get; set; }

    public UnitsType? UnitType { get; set; }

    [Range(1, long.MaxValue)]
    public long DriverId { get; set; }

    [Range(1, long.MaxValue)]
    public long CustomerId { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal From { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? To { get; set; }

    public int? AdditionalDetails { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal TotalAmount { get; set; }
}

public class AdditionalJobDto
{
    public long WaitingId { get; set; }
    public long TenantId { get; set; }
    public long JobId { get; set; }
    public string? JobKey { get; set; }
    public DateTime WaitingStartTime { get; set; }
    public DateTime WaitingEndTime { get; set; }
    public decimal Amount { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAdditionalJobRequest
{
    public long TenantId { get; set; }

    [Range(1, long.MaxValue)]
    public long JobId { get; set; }

    public DateTime WaitingStartTime { get; set; }
    public DateTime WaitingEndTime { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal Amount { get; set; }

    [MaxLength(255)]
    public string? Reason { get; set; }
}

public class UpdateAdditionalJobRequest
{
    public DateTime WaitingStartTime { get; set; }
    public DateTime WaitingEndTime { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal Amount { get; set; }

    [MaxLength(255)]
    public string? Reason { get; set; }
}

public class JobPaymentFilterDto : PaginationFilterDto
{
    public string? JobKey { get; set; }
    public SettlementType? SettlementStatus { get; set; }
}

public class JobPaymentDto
{
    public long JobPaymentId { get; set; }
    public long TenantId { get; set; }
    public string JobKey { get; set; } = string.Empty;
    public decimal CollectedAmount { get; set; }
    public decimal? Discount { get; set; }
    public SettlementType? SettlementStatus { get; set; }
    public string? SettlementStatusLabel => SettlementStatus?.ToString();
    public string? PaymentType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateJobPaymentRequest
{
    public long TenantId { get; set; }

    [Required, MaxLength(100)]
    public string JobKey { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal CollectedAmount { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? Discount { get; set; }

    public SettlementType? SettlementStatus { get; set; } = SettlementType.Partially_Paid;

    [MaxLength(50)]
    public string? PaymentType { get; set; }
}

public class UpdateJobPaymentRequest
{
    [Required, MaxLength(100)]
    public string JobKey { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal CollectedAmount { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? Discount { get; set; }

    public SettlementType? SettlementStatus { get; set; }

    [MaxLength(50)]
    public string? PaymentType { get; set; }
}
