using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Configurations;
public class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("JournalEntryLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.JournalEntryId)
            .IsRequired();

        builder.Property(l => l.AccountId)
            .IsRequired();

        builder.Property(l => l.Description)
            .HasMaxLength(1000);

        // Owns Money for Debit
        builder.OwnsOne(l => l.Debit, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("DebitAmount")
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);

            money.Property(m => m.Currency)
                .HasColumnName("DebitCurrency")
                .HasMaxLength(3)
                .HasDefaultValue("USD");
        });

        // Owns Money for Credit
        builder.OwnsOne(l => l.Credit, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("CreditAmount")
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);

            money.Property(m => m.Currency)
                .HasColumnName("CreditCurrency")
                .HasMaxLength(3)
                .HasDefaultValue("USD");
        });

        // Foreign key to ChartOfAccounts for AccountId
        builder.HasOne(l => l.Account)
            .WithMany()
            .HasForeignKey(l => l.AccountId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Foreign key to JournalEntries for JournalEntryId
        // (This is also defined in JournalEntryConfiguration but we configure it here too for clarity)
        builder.HasOne(l => l.JournalEntry)
            .WithMany(je => je.Lines)
            .HasForeignKey(l => l.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // Ignore domain events collection (not persisted)
        builder.Ignore(l => l.DomainEvents);
    }
}
