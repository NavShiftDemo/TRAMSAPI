using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("tb_trams_job");

        builder.HasKey(e => e.JobId);
        builder.Property(e => e.JobId)
               .HasColumnName("job_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.JobKey)
               .HasColumnName("job_key")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.CustomerId)
               .HasColumnName("customer_id")
               .IsRequired();

        builder.Property(e => e.JobStartDate)
               .HasColumnName("job_start_date")
               .HasColumnType("date")
               .IsRequired();

        builder.Property(e => e.JobEndDate)
               .HasColumnName("job_end_date")
               .HasColumnType("date");

        builder.Property(e => e.WorkLocation)
               .HasColumnName("work_location")
               .HasMaxLength(255);

        builder.Property(e => e.JobStatus)
               .HasColumnName("job_status")
               .HasConversion<int>()
               .HasDefaultValue(JobStatusType.Scheduled)
               .HasSentinel((JobStatusType)0)
               .IsRequired();

        builder.Property(e => e.SubtotalAmount)
               .HasColumnName("subtotal_amount")
               .HasColumnType("numeric(18,2)")
               .HasDefaultValue(0m)
               .IsRequired();

        builder.Property(e => e.AdditionalAmount)
               .HasColumnName("additional_amount")
               .HasColumnType("numeric(18,2)")
               .HasDefaultValue(0m)
               .IsRequired();

        builder.Property(e => e.TotalAmount)
               .HasColumnName("total_amount")
               .HasColumnType("numeric(18,2)")
               .HasDefaultValue(0m)
               .IsRequired();

        builder.Property(e => e.Notes)
               .HasColumnName("notes")
               .HasMaxLength(500);

        builder.Property(e => e.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(e => e.CreatedBy)
               .HasColumnName("created_by");

        builder.Property(e => e.UpdatedAt)
               .HasColumnName("updated_at");

        builder.Property(e => e.UpdatedBy)
               .HasColumnName("updated_by");

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasIndex(e => new { e.TenantId, e.JobKey })
               .HasDatabaseName("UX_tb_trams_job_tenant_job_key")
               .IsUnique()
               .HasFilter("is_delete = false");

        builder.HasIndex(e => new { e.TenantId, e.CreatedAt })
               .HasDatabaseName("ix_tb_trams_job_tenant_created")
               .IsDescending(false, true)
               .HasFilter("is_delete = false");

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
