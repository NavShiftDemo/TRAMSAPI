using System.ComponentModel.DataAnnotations;

namespace TRAMSAPI.Application.DTOs.TenantRegistration;

public class TenantRegistrationResponseDto
{
    public long TenantId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public long UserId { get; set; }
    public string OwnerEmail { get; set; } = string.Empty;
    public bool VerificationRequired { get; set; } = true;
    public bool IsActive { get; set; }
    public int OtpExpirySeconds { get; set; } = 300;
}

public class VerifyTenantEmailRequestDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "OTP code is required.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits.")]
    public string OtpCode { get; set; } = string.Empty;
}

public class ResendTenantOtpRequestDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;
}

public class VerifyTenantEmailResponseDto
{
    public bool Verified { get; set; }
    public long TenantId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public long UserId { get; set; }
    public string OwnerEmail { get; set; } = string.Empty;
}
