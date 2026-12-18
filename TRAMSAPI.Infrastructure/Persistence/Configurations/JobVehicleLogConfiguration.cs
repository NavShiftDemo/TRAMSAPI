using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class JobVehicleLogConfiguration : IEntityTypeConfiguration<JobVehicleLog>
{
    public void Configure(EntityTypeBuilder<JobVehicleLog> builder)
    {
        builder.ToTable("tb_trams_job_vehicle_log");

        builder.HasKey(e => e.JobVehicleLogId);
        builder.Property(e => e.JobVehicleLogId)
               .HasColumnName("job_vehicle_log_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.JobId)
               .HasColumnName("job_id")
               .IsRequired();

        builder.Property(e => e.WorkDate)
               .HasColumnName("work_date")
               .HasColumnType("date")
               .IsRequired();

        builder.Property(e => e.VehicleId)
               .HasColumnName("vehicle_id")
               .IsRequired();

        builder.Property(e => e.ImplementAssetId)
               .HasColumnName("implement_asset_id");

        builder.Property(e => e.RateCardId)
               .HasColumnName("rate_card_id");

        builder.Property(e => e.StartReading)
               .HasColumnName("start_reading")
               .HasColumnType("numeric(18,2)");

        builder.Property(e => e.EndReading)
               .HasColumnName("end_reading")
               .HasColumnType("numeric(18,2)");

        builder.Property(e => e.StartTime)
               .HasColumnName("start_time");

        builder.Property(e => e.EndTime)
               .HasColumnName("end_time");

        builder.Property(e => e.LineTotalAmount)
               .HasColumnName("line_total_amount")
               .HasColumnType("numeric(18,2)")
               .HasDefaultValue(0m)
               .IsRequired();

        builder.Property(e => e.Remarks)
               .HasColumnName("remarks")
               .HasMaxLength(500);

        builder.Property(e => e.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(e => e.CreatedBy)
               .HasColumnName("created_by");

        builder.HasOne(e => e.Job)
               .WithMany(j => j.VehicleLogs)
               .HasForeignKey(e => e.JobId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Vehicle)
               .WithMany(v => v.JobVehicleLogs)
               .HasForeignKey(e => e.VehicleId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ImplementAsset)
               .WithMany()
               .HasForeignKey(e => e.ImplementAssetId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.RateCard)
               .WithMany()
               .HasForeignKey(e => e.RateCardId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasIndex(e => new { e.TenantId, e.JobId })
               .HasDatabaseName("ix_tb_trams_jvl_tenant_job")
               .HasFilter("is_delete = false");

        builder.HasIndex(e => new { e.TenantId, e.VehicleId, e.WorkDate })
               .HasDatabaseName("ix_tb_trams_jvl_tenant_vehicle_date")
               .IsDescending(false, false, true)
               .HasFilter("is_delete = false");

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
