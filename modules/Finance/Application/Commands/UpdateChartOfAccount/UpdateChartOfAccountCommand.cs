using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Enums;
using MediatR;

namespace Finance.Application.Commands.UpdateChartOfAccount;
public class UpdateChartOfAccountCommand : IRequest<Result<ChartOfAccountDto>>
{
public Guid Id { get; init; }
public string AccountName { get; init; } = string.Empty;
public AccountType AccountType { get; init; }
public Guid? ParentAccountId { get; init; }
public string? Description { get; init; }
public bool IsActive { get; init; }
}
