using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Inventory;
public class ProductDto
{
public Guid Id { get; set; }
public string ProductCode { get; set; } = string.Empty;
public string Name { get; set; } = string.Empty;
public string? Description { get; set; }
public ProductCategory Category { get; set; }
public string UnitOfMeasure { get; set; } = string.Empty;
public decimal UnitPrice { get; set; }
public decimal CurrentStock { get; set; }
public decimal ReorderLevel { get; set; }
public bool IsActive { get; set; }
}
