using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Inventory;
public class StockMovementDto
{
public Guid Id { get; set; }
public Guid ProductId { get; set; }
public string ProductCode { get; set; } = string.Empty;
public string ProductName { get; set; } = string.Empty;
public StockMovementType MovementType { get; set; }
public decimal Quantity { get; set; }
public decimal UnitCost { get; set; }
public string? Reference { get; set; }
public string? Notes { get; set; }
public DateTime MovementDate { get; set; }
}
