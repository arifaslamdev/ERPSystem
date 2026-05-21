using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Finance;
public class CreateChartOfAccountRequest
{
public string AccountCode { get; set; } = string.Empty;
public string AccountName { get; set; } = string.Empty;
public AccountType AccountType { get; set; }
public Guid? ParentAccountId { get; set; }
public string? Description { get; set; }
public string Currency { get; set; } = "USD";
}
