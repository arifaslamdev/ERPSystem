using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Enums;
using MediatR;

namespace Finance.Application.Commands.CreateChartOfAccount;

public class CreateChartOfAccountCommand : IRequest<Result<ChartOfAccountDto>>
{
    public string AccountCode { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public AccountType AccountType { get; init; }
    public Guid? ParentAccountId { get; init; }
    public string? Description { get; init; }
}
