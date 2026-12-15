using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class RateCardItemConfiguration : IEntityTypeConfiguration<RateCardItem>
{
    public void Configure(EntityTypeBuilder<RateCardItem> builder)
    {
        builder.ToTable("tb_trams_rate_card_item");

        builder.HasKey(e => e.RateCardItemId);
        builder.Property(e => e.RateCardItemId)
               .HasColumnName("rate_card_item_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.RateCardId)
               .HasColumnName("rate_card_id")
               .IsRequired();

        builder.Property(e => e.ChargeType)
               .HasColumnName("charge_type")
               .HasConversion<int>()
               .IsRequired();

        builder.Property(e => e.UnitType)
               .HasColumnName("unit_type")
               .HasConversion<int>()
               .IsRequired();

        builder.Property(e => e.UnitRate)
               .HasColumnName("unit_rate")
               .HasColumnType("numeric(18,2)")
               .IsRequired();

        builder.Property(e => e.MinUnits)
               .HasColumnName("min_units")
               .HasColumnType("numeric(18,2)")
               .HasDefaultValue(0m);

        builder.Property(e => e.IsMandatory)
               .HasColumnName("is_mandatory")
               .HasDefaultValue(true)
               .IsRequired();

        builder.HasOne(e => e.RateCard)
               .WithMany(r => r.Items)
               .HasForeignKey(e => e.RateCardId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasIndex(e => new { e.TenantId, e.RateCardId })
               .HasDatabaseName("ix_tb_trams_rate_card_item_card")
               .HasFilter("is_delete = false");

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
