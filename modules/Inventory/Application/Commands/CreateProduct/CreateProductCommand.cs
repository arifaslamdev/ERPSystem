using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Enums;
using MediatR;

namespace Inventory.Application.Commands.CreateProduct;
public class CreateProductCommand : IRequest<Result<ProductDto>>
{
public string ProductCode { get; init; } = string.Empty;
public string Name { get; init; } = string.Empty;
public string? Description { get; init; }
public ProductCategory Category { get; init; }
public string UnitOfMeasure { get; init; } = string.Empty;
public decimal UnitPrice { get; init; }
public string Currency { get; init; } = "USD";
public decimal ReorderLevel { get; init; }
}
