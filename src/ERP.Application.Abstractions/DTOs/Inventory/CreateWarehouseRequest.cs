namespace ERP.Application.DTOs.Inventory;
public class CreateWarehouseRequest
{
public string Code { get; set; } = string.Empty;
public string Name { get; set; } = string.Empty;
public string? Location { get; set; }
public decimal? Capacity { get; set; }
}
