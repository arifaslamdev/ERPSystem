using HR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// Complex owned types - could consolidate but keeping separate for clarity
// Note: Many Money fields means wide table - consider normalization if needed
namespace HR.Infrastructure.Configurations;
public class PayrollConfiguration : IEntityTypeConfiguration<Payroll>
{
public void Configure(EntityTypeBuilder<Payroll> builder)
{
    builder.ToTable("Payrolls", "hr");

    builder.HasKey(p => p.Id);

    builder.Property(p => p.EmployeeId).IsRequired();
    builder.Property(p => p.Status).HasConversion<string>();
    builder.Property(p => p.ProcessedDate).IsRequired(false);
    builder.Property(p => p.ProcessedBy).IsRequired(false);
    builder.Property(p => p.Notes).HasMaxLength(2000);

    // Period for overlap detection
    builder.OwnsOne(p => p.Period, period =>
    {
        period.Property(pv => pv.StartDate).HasColumnName("PeriodStartDate").IsRequired();
        period.Property(pv => pv.EndDate).HasColumnName("PeriodEndDate").IsRequired();
        // Index for query optimization
        period.HasIndex(pv => new { pv.StartDate, pv.EndDate }).HasDatabaseName("IX_Payrolls_Period");
    });

    // Money fields - currently expanding to columns, could use JSON if many more added
    builder.OwnsOne(p => p.BaseSalary, money =>
    {
        money.Property(m => m.Amount).HasColumnName("BaseSalaryAmount").HasPrecision(18, 2).IsRequired();
        money.Property(m => m.Currency).HasColumnName("BaseSalaryCurrency").HasMaxLength(3).IsRequired();
    });

    builder.OwnsOne(p => p.Allowances, money =>
    {
        money.Property(m => m.Amount).HasColumnName("AllowancesAmount").HasPrecision(18, 2).IsRequired();
        money.Property(m => m.Currency).HasColumnName("AllowancesCurrency").HasMaxLength(3).IsRequired();
    });

    builder.OwnsOne(p => p.Deductions, money =>
    {
        money.Property(m => m.Amount).HasColumnName("DeductionsAmount").HasPrecision(18, 2).IsRequired();
        money.Property(m => m.Currency).HasColumnName("DeductionsCurrency").HasMaxLength(3).IsRequired();
    });

    builder.OwnsOne(p => p.GrossSalary, money =>
    {
        money.Property(m => m.Amount).HasColumnName("GrossSalaryAmount").HasPrecision(18, 2).IsRequired();
        money.Property(m => m.Currency).HasColumnName("GrossSalaryCurrency").HasMaxLength(3).IsRequired();
    });

    builder.OwnsOne(p => p.NetSalary, money =>
    {
        money.Property(m => m.Amount).HasColumnName("NetSalaryAmount").HasPrecision(18, 2).IsRequired();
        money.Property(m => m.Currency).HasColumnName("NetSalaryCurrency").HasMaxLength(3).IsRequired();
    });

    // FK - cascade makes sense, orphan payrolls are useless
    builder.HasOne(p => p.Employee)
        .WithMany(e => e.Payrolls)
        .HasForeignKey(p => p.EmployeeId)
        .OnDelete(DeleteBehavior.Cascade)
        .HasConstraintName("FK_Payrolls_Employees_EmployeeId");

    builder.HasIndex(p => p.EmployeeId).HasDatabaseName("IX_Payrolls_EmployeeId");
    builder.Ignore(p => p.DomainEvents);
}
}
