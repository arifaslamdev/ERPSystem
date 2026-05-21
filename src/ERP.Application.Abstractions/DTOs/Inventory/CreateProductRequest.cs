using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Inventory;
public sealed record CreateProductRequest
{
public string ProductCode { get; set; } = string.Empty;
public string Name { get; set; } = string.Empty;
public string? Description { get; set; }
public ProductCategory Category { get; set; }
public string UnitOfMeasure { get; set; } = string.Empty;
public decimal UnitPrice { get; set; }
public decimal ReorderLevel { get; set; }
public string Currency { get; set; } = "USD";
}
