using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Configurations;
public class ChartOfAccountConfiguration : IEntityTypeConfiguration<ChartOfAccount>
{
public void Configure(EntityTypeBuilder<ChartOfAccount> builder)
    {
        builder.ToTable("ChartOfAccounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.AccountCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(a => a.AccountCode)
            .IsUnique();

        // Index for filtering active accounts
        builder.HasIndex(a => a.IsActive);

        // Index for filtering by account type
        builder.HasIndex(a => a.AccountType);

        // Composite index for common queries
        builder.HasIndex(a => new { a.IsActive, a.AccountType });

        builder.Property(a => a.AccountName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.AccountType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.Description)
            .HasMaxLength(1000);

        builder.Property(a => a.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Owns Money value object for Balance
        builder.OwnsOne(a => a.Balance, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("BalanceAmount")
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);

            money.Property(m => m.Currency)
                .HasColumnName("BalanceCurrency")
                .HasMaxLength(3)
                .HasDefaultValue("USD");
        });

        // Self-referencing foreign key for hierarchical accounts
        builder.HasOne(a => a.ParentAccount)
            .WithMany(a => a.Children)
            .HasForeignKey(a => a.ParentAccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // Ignore domain events collection (not persisted)
        builder.Ignore(a => a.DomainEvents);

        // Ignore navigation-only or computed properties
        builder.Navigation(a => a.Children).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
