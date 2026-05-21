using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Inventory;
public class CreateStockMovementRequest
{
public Guid ProductId { get; set; }
public StockMovementType MovementType { get; set; }
public decimal Quantity { get; set; }
public decimal UnitCost { get; set; }
public string? Reference { get; set; }
public string? Notes { get; set; }
public string Currency { get; set; } = "USD";
public Guid? ProcessedBy { get; set; }
public Guid? WarehouseId { get; set; }
}
