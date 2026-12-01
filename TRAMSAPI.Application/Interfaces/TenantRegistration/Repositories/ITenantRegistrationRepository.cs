
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface ITenantRegistrationRepository
{
    Task<bool> CompanyEmailExistsAsync(string email);

    Task<bool> OwnerEmailExistsAsync(string email);

    Task RegisterAsync(
        TenantMaster tenant,
        User owner,
        Role ownerRole,
        UserRoleMapping userRoleMapping
    );
}
