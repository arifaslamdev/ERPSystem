using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Reporting;
public class InventoryReportRequest
{
public ProductCategory? Category { get; set; }
public bool IncludeZeroStock { get; set; } = true;
}
