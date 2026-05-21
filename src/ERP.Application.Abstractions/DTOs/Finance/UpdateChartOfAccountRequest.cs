using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Finance;
public class UpdateChartOfAccountRequest
{
public Guid Id { get; set; }
public string AccountName { get; set; } = string.Empty;
public AccountType AccountType { get; set; }
public Guid? ParentAccountId { get; set; }
public string? Description { get; set; }
public bool IsActive { get; set; }
}
