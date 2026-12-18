using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class JobBillingItemConfiguration : IEntityTypeConfiguration<JobBillingItem>
{
    public void Configure(EntityTypeBuilder<JobBillingItem> builder)
    {
        builder.ToTable("tb_trams_job_billing_item");

        builder.HasKey(e => e.JobBillingItemId);
        builder.Property(e => e.JobBillingItemId)
               .HasColumnName("job_billing_item_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.JobVehicleLogId)
               .HasColumnName("job_vehicle_log_id")
               .IsRequired();

        builder.Property(e => e.ChargeType)
               .HasColumnName("charge_type")
               .HasConversion<int>()
               .IsRequired();

        builder.Property(e => e.UnitType)
               .HasColumnName("unit_type")
               .HasConversion<int>()
               .IsRequired();

        builder.Property(e => e.Quantity)
               .HasColumnName("quantity")
               .HasColumnType("numeric(18,2)")
               .IsRequired();

        builder.Property(e => e.RatePerUnit)
               .HasColumnName("rate_per_unit")
               .HasColumnType("numeric(18,2)")
               .IsRequired();

        builder.Property(e => e.Amount)
               .HasColumnName("amount")
               .HasColumnType("numeric(18,2)")
               .IsRequired();

        builder.Property(e => e.Description)
               .HasColumnName("description")
               .HasMaxLength(255);

        builder.HasOne(e => e.JobVehicleLog)
               .WithMany(l => l.BillingItems)
               .HasForeignKey(e => e.JobVehicleLogId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasIndex(e => new { e.TenantId, e.JobVehicleLogId })
               .HasDatabaseName("ix_tb_trams_jbi_tenant_log")
               .HasFilter("is_delete = false");

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
