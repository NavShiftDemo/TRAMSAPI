using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class MenuMasterConfiguration : IEntityTypeConfiguration<MenuMaster>
{
    public void Configure(EntityTypeBuilder<MenuMaster> builder)
    {
        builder.ToTable("tb_trams_menu_master");

        builder.HasKey(e => e.MenuId);
        builder.Property(e => e.MenuId)
               .HasColumnName("menu_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.MenuName)
               .HasColumnName("menu_name")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.MenuKey)
               .HasColumnName("menu_key")
               .HasMaxLength(100)
               .IsRequired();

        builder.HasIndex(e => e.MenuKey)
               .IsUnique()
               .HasFilter("is_delete = false");

        builder.Property(e => e.ParentMenuId)
               .HasColumnName("parent_menu_id");

        builder.HasIndex(e => e.ParentMenuId);

        builder.HasOne(e => e.ParentMenu)
               .WithMany(m => m.SubMenus)
               .HasForeignKey(e => e.ParentMenuId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsSystemMenu)
               .HasColumnName("is_system_menu")
               .HasDefaultValue(false);

        builder.Property(e => e.DisplayOrder)
               .HasColumnName("display_order")
               .HasDefaultValue(0);

        builder.Property(e => e.IsActive)
               .HasColumnName("is_active")
               .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(e => e.CreatedBy)
               .HasColumnName("created_by");

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
