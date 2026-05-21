using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Configurations;
public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.HasKey(sm => sm.Id);

        builder.Property(sm => sm.ProductId)
            .IsRequired();

        builder.Property(sm => sm.MovementType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(sm => sm.Quantity)
            .HasPrecision(18, 4)
            .IsRequired();

        // Owns Money value object for UnitCost
        builder.OwnsOne(sm => sm.UnitCost, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("UnitCostAmount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("UnitCostCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(sm => sm.Reference)
            .IsRequired(false)
            .HasMaxLength(100);

        builder.Property(sm => sm.Notes)
            .IsRequired(false)
            .HasMaxLength(2000);

        builder.Property(sm => sm.MovementDate)
            .IsRequired();

        builder.Property(sm => sm.ProcessedBy)
            .IsRequired(false);

        // Foreign key to Products for ProductId
        builder.HasOne(sm => sm.Product)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(sm => sm.ProductId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        // Index on MovementDate for time-based queries
        builder.HasIndex(sm => sm.MovementDate);

        // Index on ProductId for product-specific queries
        builder.HasIndex(sm => sm.ProductId);

        // Composite index for product + date range queries
        builder.HasIndex(sm => new { sm.ProductId, sm.MovementDate });

        // Ignore domain events collection (not persisted, inherited from BaseEntity)
        builder.Ignore(sm => sm.DomainEvents);
    }
}
