namespace ERP.Application.DTOs.Inventory;
public class InventoryStatusDto
{
public Guid ProductId { get; set; }
public string ProductCode { get; set; } = string.Empty;
public string ProductName { get; set; } = string.Empty;
public decimal CurrentStock { get; set; }
public decimal UnitPrice { get; set; }
public decimal TotalValue { get; set; }
public decimal ReorderLevel { get; set; }
public bool NeedsReorder { get; set; }
}
