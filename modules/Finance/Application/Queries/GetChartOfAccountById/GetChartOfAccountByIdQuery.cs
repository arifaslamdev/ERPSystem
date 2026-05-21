using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using MediatR;

namespace Finance.Application.Queries.GetChartOfAccountById;

public record GetChartOfAccountByIdQuery(Guid Id) : IRequest<Result<ChartOfAccountDto>>;