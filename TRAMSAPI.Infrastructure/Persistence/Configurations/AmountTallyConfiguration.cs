using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class AmountTallyConfiguration : IEntityTypeConfiguration<AmountTally>
{
    public void Configure(EntityTypeBuilder<AmountTally> builder)
    {
        builder.ToTable("tb_trams_amount_tally");

        builder.HasKey(e => e.AmountTallyId);
        builder.Property(e => e.AmountTallyId)
               .HasColumnName("amount_tally_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.UserId)
               .HasColumnName("user_id")
               .IsRequired();

        builder.Property(e => e.JobCrewId)
               .HasColumnName("job_crew_id");

        builder.Property(e => e.Amount)
               .HasColumnName("amount")
               .HasColumnType("numeric(18,2)")
               .IsRequired();

        builder.Property(e => e.TransactionType)
               .HasColumnName("transaction_type")
               .HasConversion<int>()
               .IsRequired();

        builder.Property(e => e.Incentive)
               .HasColumnName("incentive")
               .HasColumnType("numeric(18,2)");

        builder.Property(e => e.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(e => e.CreatedBy)
               .HasColumnName("created_by");

        builder.HasOne(e => e.User)
               .WithMany(u => u.AmountTallies)
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.JobCrewAssignment)
               .WithMany(c => c.AmountTallies)
               .HasForeignKey(e => e.JobCrewId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasIndex(e => new { e.TenantId, e.CreatedAt })
               .HasDatabaseName("ix_tb_trams_amount_tally_tenant_created")
               .IsDescending(false, true)
               .HasFilter("is_delete = false");

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
