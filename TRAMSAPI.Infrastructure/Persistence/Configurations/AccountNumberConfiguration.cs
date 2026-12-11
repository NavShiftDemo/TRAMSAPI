using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Persistence.Configurations;

public class AccountNumberConfiguration : IEntityTypeConfiguration<AccountNumber>
{
    public void Configure(EntityTypeBuilder<AccountNumber> builder)
    {
        builder.ToTable("tb_trams_account_number");

        builder.HasKey(e => e.AccountId);
        builder.Property(e => e.AccountId)
               .HasColumnName("account_id")
               .ValueGeneratedOnAdd();

        builder.Property(e => e.TenantId)
               .HasColumnName("tenant_id")
               .IsRequired();

        builder.Property(e => e.UserId)
               .HasColumnName("user_id")
               .IsRequired();

        builder.Property(e => e.AccountNo)
               .HasColumnName("account_no")
<<<<<<< HEAD
               .HasMaxLength(255)
=======
               .HasMaxLength(256)
>>>>>>> 3f9aea11707bbd9e7c5e3eb23c09ffac3c7a49ff
               .IsRequired();

        builder.Property(e => e.Nonencrypted)
               .HasColumnName("nonencrypted")
               .IsRequired();

        builder.Property(e => e.BankName)
               .HasColumnName("bank_name")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.IFSC)
               .HasColumnName("ifsc")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(e => e.BranchName)
               .HasColumnName("branch_name")
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.MobileNumber)
               .HasColumnName("mobile_number")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(e => e.CreatedAt)
               .HasColumnName("created_at")
               .IsRequired();

        builder.Property(e => e.CreatedBy)
               .HasColumnName("created_by");

        builder.HasOne(e => e.User)
               .WithMany(u => u.AccountNumbers)
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.IsDelete)
               .HasColumnName("is_delete")
               .HasDefaultValue(false)
               .IsRequired();

        builder.HasQueryFilter(e => !e.IsDelete);
    }
}
