using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Finance;
public class ChartOfAccountDto
{
public Guid Id { get; set; }
public string AccountCode { get; set; } = string.Empty;
public string AccountName { get; set; } = string.Empty;
public AccountType AccountType { get; set; }
public Guid? ParentAccountId { get; set; }
public bool IsActive { get; set; }
public decimal Balance { get; set; }
}
