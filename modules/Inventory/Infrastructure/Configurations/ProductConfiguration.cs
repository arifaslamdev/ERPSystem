using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// TODO: Split into separate files if more entities added to this namespace
// Currently keeping configs together for easier discovery
namespace Inventory.Infrastructure.Configurations;
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.ProductCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(p => p.ProductCode)
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.Description)
            .IsRequired(false)
            .HasMaxLength(2000);

        builder.Property(p => p.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(p => p.UnitOfMeasure)
            .IsRequired()
            .HasMaxLength(10);

        // Owns Money value object for UnitPrice
        builder.OwnsOne(p => p.UnitPrice, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("UnitPriceAmount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("UnitPriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(p => p.CurrentStock)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(p => p.ReorderLevel)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired();

        // HasMany StockMovements with foreign key, cascade delete
        builder.HasMany(p => p.StockMovements)
            .WithOne(sm => sm.Product)
            .HasForeignKey(sm => sm.ProductId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // Ignore domain events collection (not persisted)
        builder.Ignore(p => p.DomainEvents);

        // Ignore computed properties
        builder.Ignore(p => p.NeedsReorder);

        // Use field access for StockMovements collection
        builder.Navigation(p => p.StockMovements).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
