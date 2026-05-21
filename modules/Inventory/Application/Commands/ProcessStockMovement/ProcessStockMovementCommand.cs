using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Enums;
using MediatR;

namespace Inventory.Application.Commands.ProcessStockMovement;
public class ProcessStockMovementCommand : IRequest<Result<StockMovementDto>>
{
public Guid ProductId { get; init; }
public StockMovementType MovementType { get; init; }
public decimal Quantity { get; init; }
public decimal UnitCost { get; init; }
public string Currency { get; init; } = "USD";
public string? Reference { get; init; }
public string? Notes { get; init; }
public Guid? ProcessedBy { get; init; }
public Guid? WarehouseId { get; init; }
}
