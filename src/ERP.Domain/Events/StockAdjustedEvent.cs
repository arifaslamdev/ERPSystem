using ERP.Domain.Enums;

namespace ERP.Domain.Events;
public class StockAdjustedEvent : DomainEventBase
{
public Guid ProductId { get; }
public Guid WarehouseId { get; }
public StockMovementType MovementType { get; }
public decimal QuantityChange { get; }
public decimal NewQuantityOnHand { get; }
public string Reason { get; }
public string AdjustedBy { get; }
    public StockAdjustedEvent(
        Guid productId,
        Guid warehouseId,
        StockMovementType movementType,
        decimal quantityChange,
        decimal newQuantityOnHand,
        string reason,
        string adjustedBy)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));
        if (warehouseId == Guid.Empty)
            throw new ArgumentException("Warehouse ID cannot be empty.", nameof(warehouseId));
        ArgumentNullException.ThrowIfNull(reason);
        ArgumentNullException.ThrowIfNull(adjustedBy);

        ProductId = productId;
        WarehouseId = warehouseId;
        MovementType = movementType;
        QuantityChange = quantityChange;
        NewQuantityOnHand = newQuantityOnHand;
        Reason = reason;
        AdjustedBy = adjustedBy;
    }
}
