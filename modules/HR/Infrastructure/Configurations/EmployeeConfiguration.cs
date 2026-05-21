using HR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// FIXME: Need to add index on (Status, DepartmentId) for common query pattern
// Current indexes work but this combo is heavily used in filtering
namespace HR.Infrastructure.Configurations;
public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
public void Configure(EntityTypeBuilder<Employee> builder)
    {
        // Table mapping
        builder.ToTable("Employees");

        // Primary key
        builder.HasKey(e => e.Id);

        // Properties
        builder.Property(e => e.EmployeeCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(e => e.Phone)
            .HasMaxLength(50);

        builder.Property(e => e.Position)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(e => e.HireDate)
            .IsRequired();

        builder.Property(e => e.TerminationDate);

        // Unique indexes
        builder.HasIndex(e => e.EmployeeCode)
            .IsUnique()
            .HasDatabaseName("IX_Employees_EmployeeCode");

        builder.HasIndex(e => e.Email)
            .IsUnique()
            .HasDatabaseName("IX_Employees_Email");

        // Owns Money value object for BaseSalary
        builder.OwnsOne(e => e.BaseSalary, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("BaseSalaryAmount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("BaseSalaryCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Owns Address value object
        builder.OwnsOne(e => e.Address, address =>
        {
            address.Property(a => a.Street)
                .HasColumnName("AddressStreet")
                .HasMaxLength(300)
                .IsRequired();

            address.Property(a => a.City)
                .HasColumnName("AddressCity")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(a => a.State)
                .HasColumnName("AddressState")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(a => a.Country)
                .HasColumnName("AddressCountry")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(a => a.PostalCode)
                .HasColumnName("AddressZipCode")
                .HasMaxLength(20)
                .IsRequired();
        });

        // FK to Departments
        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_Employees_Departments_DepartmentId");

        // HasMany Payrolls navigation
        builder.HasMany(e => e.Payrolls)
            .WithOne(p => p.Employee)
            .HasForeignKey(p => p.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Payrolls_Employees_EmployeeId");

        // Ignore domain events (not persisted)
        builder.Ignore(e => e.DomainEvents);
    }
}
