using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class FuelTypeConfiguration : IEntityTypeConfiguration<FuelType>
{
    public void Configure(EntityTypeBuilder<FuelType> builder)
    {
        builder.ToTable("tb_trams_fuel_type");

        builder.HasKey(e => e.FuelTypeId);
        builder.Property(e => e.FuelTypeId)
               .HasColumnName("fuel_type_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.FuelName)
               .HasColumnName("fuel_name")
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(e => e.Status)
               .HasColumnName("status")
               .HasDefaultValue(VehicleMasterStatus.Active)
               .HasSentinel((VehicleMasterStatus)(-1));

        builder.Property(e => e.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(e => e.CreatedBy)
               .HasColumnName("created_by")
               .IsRequired();

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
