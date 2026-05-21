using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using MediatR;

namespace Finance.Application.Queries.GetFinancialSummary;
public class GetFinancialSummaryQuery : IRequest<Result<FinancialSummaryDto>>
{
public DateTime PeriodStart { get; init; }
public DateTime PeriodEnd { get; init; }
}
