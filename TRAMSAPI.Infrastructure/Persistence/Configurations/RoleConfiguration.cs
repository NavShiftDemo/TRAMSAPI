using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("tb_trams_role");

        builder.HasKey(e => e.RoleId);
        builder.Property(e => e.RoleId)
               .HasColumnName("role_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.RoleName)
               .HasColumnName("role_name")
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(e => e.Description)
               .HasColumnName("description")
               .HasMaxLength(255);

        builder.Property(e => e.IsSystemRole)
               .HasColumnName("is_system_role")
               .HasDefaultValue(false);

        builder.Property(e => e.IsActive)
               .HasColumnName("is_active")
               .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(e => e.CreatedBy)
               .HasColumnName("created_by");

        // Partial unique index so soft-deleted roles do not block re-creating the same role name
        builder.HasIndex(e => new { e.TenantId, e.RoleName })
               .IsUnique()
               .HasFilter("is_delete = false");

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
