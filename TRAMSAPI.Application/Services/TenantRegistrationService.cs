using TRAMSAPI.Application.DTOs.TenantRegistration;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class TenantRegistrationService : ITenantRegistrationService
{
    private readonly ITenantRegistrationRepository _repository;

    public TenantRegistrationService(ITenantRegistrationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> RegisterTenantAsync(TenantRegistrationRequestDto request)
    {
        string companyEmail = request.CompanyEmail.Trim().ToLowerInvariant();
        string ownerEmail = request.OwnerEmail.Trim().ToLowerInvariant();

        if (await _repository.CompanyEmailExistsAsync(companyEmail))
        {
            throw new InvalidOperationException(
                "This company email is already registered.");
        }

        if (await _repository.OwnerEmailExistsAsync(ownerEmail))
        {
            throw new InvalidOperationException(
                "This owner email is already registered.");
        }

        var now = DateTime.UtcNow;

        // Create tenant
        var tenant = new TenantMaster
        {
            BusinessName = request.BusinessName.Trim(),
            TenantCode = Guid.NewGuid().ToString("N")[..12].ToUpper(),
            CompanyEmail = companyEmail,
            CompanyPhoneNo = request.CompanyPhoneNo.Trim(),
            IsActive = true,
            CreatedAt = now
        };

        // Create first owner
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

        // Create tenant-specific Owner role
        var ownerRole = new Role
        {
            RoleName = "Owner",
            Description = "Primary owner of the registered business",
            IsSystemRole = true,
            IsActive = true,
            CreatedAt = now
        };

        // Link owner to Owner role
        var userRoleMapping = new UserRoleMapping
        {
            IsActive = true,
            CreatedAt = now
        };

        await _repository.RegisterAsync(
            tenant,
            owner,
            ownerRole,
            userRoleMapping
        );

        return true;
    }
}
