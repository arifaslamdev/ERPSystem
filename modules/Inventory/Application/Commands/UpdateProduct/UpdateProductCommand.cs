using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Enums;
using MediatR;

namespace Inventory.Application.Commands.UpdateProduct;
public class UpdateProductCommand : IRequest<Result<ProductDto>>
{
public Guid Id { get; init; }
public string Name { get; init; } = string.Empty;
public string? Description { get; init; }
public ProductCategory Category { get; init; }
public string UnitOfMeasure { get; init; } = string.Empty;
public decimal UnitPrice { get; init; }
public string Currency { get; init; } = "USD";
public decimal ReorderLevel { get; init; }
public bool IsActive { get; init; }
}
