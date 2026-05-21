using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// Simple config - not much to configure here
// May add location-specific settings later
namespace Inventory.Infrastructure.Configurations;
public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
public void Configure(EntityTypeBuilder<Warehouse> builder)
{
    builder.ToTable("Warehouses", "inventory");

    builder.HasKey(w => w.Id);

    builder.Property(w => w.Code).IsRequired().HasMaxLength(20);
    builder.HasIndex(w => w.Code).IsUnique();

    builder.Property(w => w.Name).IsRequired().HasMaxLength(500);
    builder.Property(w => w.Location).HasMaxLength(500); // nullable
    builder.Property(w => w.IsActive).IsRequired().HasDefaultValue(true);

    // Capacity is optional - not all warehouses have fixed capacity
    builder.Property(w => w.Capacity).HasPrecision(18, 4);

    builder.Ignore(w => w.DomainEvents);
}
}
