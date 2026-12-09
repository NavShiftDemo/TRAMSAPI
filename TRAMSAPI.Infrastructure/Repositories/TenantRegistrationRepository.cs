using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;
using TRAMSAPI.Infrastructure.Persistence;
using TRAMSAPI.Infrastructure.Persistence.Seeds;

namespace TRAMSAPI.Infrastructure.Repositories;

public class TenantRegistrationRepository : ITenantRegistrationRepository
{
    private readonly ApplicationDbContext _context;

    public TenantRegistrationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CompanyEmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _context.TenantMasters.AnyAsync(t =>
            t.CompanyEmail != null &&
            t.CompanyEmail.Trim().ToLower() == normalizedEmail,
            cancellationToken);
    }

    public async Task<bool> OwnerEmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _context.Users.AnyAsync(u =>
            u.Email != null &&
            u.Email.Trim().ToLower() == normalizedEmail,
            cancellationToken);
    }

    public async Task RegisterAsync(
        TenantMaster tenant,
        User owner,
        UserRoleMapping userRoleMapping,
        UserOtpVerification otpVerification,
        CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            // 2. Reuse the shared seeded Owner role (TenantId = 0) across all tenants instead of creating per-tenant Owner roles.
            var ownerRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.TenantId == 0 && r.RoleId == UserSeedData.OwnerRoleId, cancellationToken)
                ?? await _context.Roles
                    .FirstOrDefaultAsync(r => r.TenantId == 0 && r.RoleName.ToLower() == "owner", cancellationToken);

            if (ownerRole == null)
            {
                ownerRole = new Role
                {
                    TenantId = 0,
                    RoleName = "Owner",
                    Description = "Primary owner of the registered organization",
                    IsSystemRole = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                await _context.Roles.AddAsync(ownerRole, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            // 3. Create inactive Owner user, role mapping to shared Owner role & OTP in one batch
            owner.TenantId = tenant.TenantId;
            userRoleMapping.TenantId = tenant.TenantId;
            userRoleMapping.User = owner;
            userRoleMapping.RoleId = ownerRole.RoleId;
            otpVerification.User = owner;

            await _context.Users.AddAsync(owner, cancellationToken);
            await _context.UserRoleMappings.AddAsync(userRoleMapping, cancellationToken);
            await _context.UserOtpVerifications.AddAsync(otpVerification, cancellationToken);

                await _context.Users.AddAsync(owner, cancellationToken);
                await _context.Roles.AddAsync(ownerRole, cancellationToken);
                await _context.UserRoleMappings.AddAsync(userRoleMapping, cancellationToken);
                await _context.UserOtpVerifications.AddAsync(otpVerification, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                _context.ChangeTracker.Clear();
                tenant.TenantId = 0;
                owner.UserId = 0;
                ownerRole.RoleId = 0;
                userRoleMapping.UserRoleId = 0;
                otpVerification.OtpId = 0;
                throw;
            }
        });
    }

    public async Task<User?> GetOwnerByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _context.Users
            .AsNoTracking()
            .Include(u => u.Tenant)
            .FirstOrDefaultAsync(u =>
                u.Email != null &&
                u.Email.Trim().ToLower() == normalizedEmail,
                cancellationToken);
    }

    public async Task<UserOtpVerification?> GetLatestEmailVerificationOtpAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserOtpVerifications
            .Where(o => o.UserId == userId && o.Purpose == Purpose.VERIFY_EMAIL)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task SaveEmailVerificationOtpAsync(UserOtpVerification otp, CancellationToken cancellationToken = default)
    {
        var pending = await _context.UserOtpVerifications
            .Where(o => o.UserId == otp.UserId && o.Purpose == Purpose.VERIFY_EMAIL && !o.IsVerified)
            .ToListAsync(cancellationToken);

        foreach (var item in pending)
        {
            item.AttemptCount = 3;
        }

        await _context.UserOtpVerifications.AddAsync(otp, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateOtpAsync(UserOtpVerification otp, CancellationToken cancellationToken = default)
    {
        _context.UserOtpVerifications.Update(otp);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateTenantAndOwnerAsync(
        long tenantId,
        long userId,
        long? otpId,
        CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var tenant = await _context.TenantMasters.FirstOrDefaultAsync(t => t.TenantId == tenantId, cancellationToken);
                if (tenant != null)
                {
                    tenant.IsActive = true;
                    tenant.CreatedBy ??= userId;
                    tenant.UpdatedAt = DateTime.UtcNow;
                    tenant.UpdatedBy = userId;
                }

                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
                if (user != null)
                {
                    user.IsActive = true;
                    user.CreatedBy ??= userId;
                    user.UpdatedAt = DateTime.UtcNow;
                    user.UpdatedBy = userId;
                }

                if (otpId.HasValue)
                {
                    var otp = await _context.UserOtpVerifications.FirstOrDefaultAsync(o => o.OtpId == otpId.Value, cancellationToken);
                    if (otp != null)
                    {
                        otp.IsVerified = true;
                    }
                }

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                _context.ChangeTracker.Clear();
                throw;
            }
        });
    }
}
