using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Common;
using ERP.Domain.Enums;
using MediatR;

namespace Finance.Application.Queries.GetChartOfAccounts;
public class GetChartOfAccountsQuery : IRequest<Result<PagedResult<ChartOfAccountDto>>>
{
public int PageNumber { get; init; } = 1;
public int PageSize { get; init; } = 10;
public AccountType? AccountType { get; init; }
public string? SearchTerm { get; init; }
}
