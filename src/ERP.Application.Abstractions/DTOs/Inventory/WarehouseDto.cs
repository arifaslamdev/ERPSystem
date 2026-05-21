namespace ERP.Application.DTOs.Inventory;
public class WarehouseDto
{
public Guid Id { get; set; }
public string Code { get; set; } = string.Empty;
public string Name { get; set; } = string.Empty;
public string? Location { get; set; }
public bool IsActive { get; set; }
public decimal? Capacity { get; set; }
}
