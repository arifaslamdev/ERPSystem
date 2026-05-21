using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// Consider: Add soft delete later if we need audit trail
// Currently permanent deletes for simplicity
namespace Finance.Infrastructure.Configurations;
public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
public void Configure(EntityTypeBuilder<JournalEntry> builder)
{
    builder.ToTable("JournalEntries", "finance"); // schema for multi-tenancy

    builder.HasKey(je => je.Id);

    builder.Property(je => je.EntryNumber).IsRequired().HasMaxLength(50);
    builder.HasIndex(je => je.EntryNumber).IsUnique();

    // These indexes help with reporting but add overhead for inserts
    // May need tuning based on actual query patterns
    builder.HasIndex(je => je.Status);
    builder.HasIndex(je => je.EntryDate);
    builder.HasIndex(je => new { je.Status, je.EntryDate });

    builder.Property(je => je.Description).IsRequired().HasMaxLength(2000);
    builder.Property(je => je.Status).HasConversion<string>().HasMaxLength(20);
    builder.Property(je => je.EntryDate).IsRequired();
    builder.Property(je => je.PostedBy).IsRequired(false);
    builder.Property(je => je.PostedAt).IsRequired(false);

    // Period owned type - stores as columns in same table
    builder.OwnsOne(je => je.Period, period =>
    {
        period.Property(p => p.StartDate).HasColumnName("PeriodStartDate").IsRequired();
        period.Property(p => p.EndDate).HasColumnName("PeriodEndDate").IsRequired();
    });

    // Cascade delete makes sense - orphan lines are meaningless
    builder.HasMany(je => je.Lines)
        .WithOne(l => l.JournalEntry)
        .HasForeignKey(l => l.JournalEntryId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.Ignore(je => je.DomainEvents);
    builder.Ignore(je => je.TotalDebit);
    builder.Ignore(je => je.TotalCredit);
    builder.Navigation(je => je.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
}
}
