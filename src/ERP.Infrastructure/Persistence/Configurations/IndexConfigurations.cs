using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Persistence.Configurations;

public static class IndexConfigurations
{
    public static void ApplyIndexes<T>(EntityTypeBuilder<T> builder) where T : class
    {
    }
}

// ChartOfAccount indexes
public class ChartOfAccountIndexConfiguration : IEntityTypeConfiguration<Finance.Domain.Entities.ChartOfAccount>
{
    public void Configure(EntityTypeBuilder<Finance.Domain.Entities.ChartOfAccount> builder)
    {
        builder.HasIndex(a => a.AccountCode).IsUnique();
        builder.HasIndex(a => a.ParentAccountId);
        builder.HasIndex(a => a.AccountType);
        builder.HasIndex(a => a.IsActive);
    }
}

// Product indexes
public class ProductIndexConfiguration : IEntityTypeConfiguration<Inventory.Domain.Entities.Product>
{
    public void Configure(EntityTypeBuilder<Inventory.Domain.Entities.Product> builder)
    {
        builder.HasIndex(p => p.ProductCode).IsUnique();
        builder.HasIndex(p => p.Category);
        builder.HasIndex(p => p.IsActive);
        builder.HasIndex(p => new { p.CurrentStock, p.ReorderLevel });
        builder.HasIndex(p => p.Name);
    }
}

// Warehouse indexes
public class WarehouseIndexConfiguration : IEntityTypeConfiguration<Inventory.Domain.Entities.Warehouse>
{
    public void Configure(EntityTypeBuilder<Inventory.Domain.Entities.Warehouse> builder)
    {
        builder.HasIndex(w => w.Code).IsUnique();
        builder.HasIndex(w => w.IsActive);
    }
}

// Employee indexes
public class EmployeeIndexConfiguration : IEntityTypeConfiguration<HR.Domain.Entities.Employee>
{
    public void Configure(EntityTypeBuilder<HR.Domain.Entities.Employee> builder)
    {
        builder.HasIndex(e => e.EmployeeCode).IsUnique();
        builder.HasIndex(e => e.DepartmentId);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.Email);
        builder.HasIndex(e => new { e.LastName, e.FirstName });
    }
}

// Department indexes
public class DepartmentIndexConfiguration : IEntityTypeConfiguration<HR.Domain.Entities.Department>
{
    public void Configure(EntityTypeBuilder<HR.Domain.Entities.Department> builder)
    {
        builder.HasIndex(d => d.Name);
        builder.HasIndex(d => d.ManagerId);
    }
}

// JournalEntry indexes
public class JournalEntryIndexConfiguration : IEntityTypeConfiguration<Finance.Domain.Entities.JournalEntry>
{
    public void Configure(EntityTypeBuilder<Finance.Domain.Entities.JournalEntry> builder)
    {
        builder.HasIndex(e => e.EntryNumber).IsUnique();
        builder.HasIndex(e => e.EntryDate);
        builder.HasIndex(e => e.Status);
    }
}

// User indexes
public class UserIndexConfiguration : IEntityTypeConfiguration<ERP.Domain.Entities.AppUser>
{
    public void Configure(EntityTypeBuilder<ERP.Domain.Entities.AppUser> builder)
    {
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.IsActive);
    }
}

// RefreshToken indexes
public class RefreshTokenIndexConfiguration : IEntityTypeConfiguration<ERP.Domain.Entities.RefreshToken>
{
    public void Configure(EntityTypeBuilder<ERP.Domain.Entities.RefreshToken> builder)
    {
        builder.HasIndex(rt => rt.Token).IsUnique();
        builder.HasIndex(rt => rt.UserId);
        builder.HasIndex(rt => rt.TokenFamily);
        builder.HasIndex(rt => rt.ExpiresAt);
    }
}

// AuditLog indexes
public class AuditLogIndexConfiguration : IEntityTypeConfiguration<ERP.Domain.Entities.AuditLog>
{
    public void Configure(EntityTypeBuilder<ERP.Domain.Entities.AuditLog> builder)
    {
        builder.HasIndex(a => a.CreatedAt);
        builder.HasIndex(a => a.UserId);
        builder.HasIndex(a => new { a.EntityName, a.EntityId });
        builder.HasIndex(a => new { a.EntityName, a.Action, a.CreatedAt });
    }
}
