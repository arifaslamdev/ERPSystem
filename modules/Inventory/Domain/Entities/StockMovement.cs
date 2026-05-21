using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;

namespace Inventory.Domain.Entities;

// Tracks inventory movements in/out of warehouses
public class StockMovement : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }
    public StockMovementType MovementType { get; private set; }
    public decimal Quantity { get; private set; }
    public Money UnitCost { get; private set; }
    public string? Reference { get; private set; }
    public string? Notes { get; private set; }
    public DateTime MovementDate { get; private set; }
    public Guid? ProcessedBy { get; private set; }

    public StockMovement(
        Guid productId,
        StockMovementType movementType,
        decimal quantity,
        Money unitCost,
        string? reference = null,
        string? notes = null,
        DateTime? movementDate = null,
        Guid? processedBy = null)
        : base()
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        ArgumentNullException.ThrowIfNull(unitCost);

        if (unitCost.Amount < 0)
            throw new BusinessRuleViolationException(
                "StockMovement.UnitCostCannotBeNegative",
                "Unit cost amount must be non-negative.");

        ProductId = productId;
        MovementType = movementType;
        Quantity = quantity;
        UnitCost = unitCost;
        Reference = reference?.Trim();
        Notes = notes?.Trim();
        MovementDate = movementDate ?? DateTime.UtcNow;
        ProcessedBy = processedBy;
    }

    private StockMovement() : base()
    {
        ProductId = Guid.Empty;
        MovementType = StockMovementType.In;
        Quantity = 0m;
        UnitCost = Money.Zero("USD");
        MovementDate = DateTime.UtcNow;
    }
}