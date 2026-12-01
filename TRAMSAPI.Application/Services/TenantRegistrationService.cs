
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.TenantRegistration;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class TenantRegistrationService : ITenantRegistrationService
{
    private readonly ITenantRegistrationRepository _repository;

    public TenantRegistrationService(
        ITenantRegistrationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<bool>> RegisterTenantAsync(
        TenantRegistrationRequestDto request)
    {
        string companyEmail = request.CompanyEmail.Trim().ToLowerInvariant();
        string ownerEmail = request.OwnerEmail.Trim().ToLowerInvariant();

        if (await _repository.CompanyEmailExistsAsync(companyEmail))
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.Conflict,
                "This company email is already registered.");
        }

        if (await _repository.OwnerEmailExistsAsync(ownerEmail))
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.Conflict,
                "This owner email is already registered.");
        }

        var now = DateTime.UtcNow;

        var tenant = new TenantMaster
        {
            BusinessName = request.BusinessName.Trim(),
            TenantCode = Guid.NewGuid().ToString("N")[..12].ToUpper(),
            CompanyEmail = companyEmail,
            CompanyPhoneNo = request.CompanyPhoneNo.Trim(),
            IsActive = true,
            CreatedAt = now
        };

        var owner = new User
        {
            Name = request.OwnerName.Trim(),
            Email = ownerEmail,
            PhoneNo = request.OwnerPhoneNo.Trim(),
            AlternatePhoneNo = request.AlternatePhoneNo?.Trim() ?? string.Empty,
            Address = request.Address?.Trim() ?? string.Empty,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsSystemUser = false,
            IsActive = true,
            CreatedAt = now
        };

        var ownerRole = new Role
        {
            RoleName = "Owner",
            Description = "Primary owner of the registered business",
            IsSystemRole = true,
            IsActive = true,
            CreatedAt = now
        };

        var userRoleMapping = new UserRoleMapping
        {
            IsActive = true,
            CreatedAt = now
        };

        await _repository.RegisterAsync(
            tenant,
            owner,
            ownerRole,
            userRoleMapping);

        return ServiceResult<bool>.Ok(
            true,
            "Company and owner registered successfully.");
    }
}
