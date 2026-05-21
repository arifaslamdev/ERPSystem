using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Common;
using MediatR;

namespace HR.Application.Queries.GetPayrollsByEmployee;
public class GetPayrollsByEmployeeQuery : IRequest<Result<PagedResult<PayrollDto>>>
{
public Guid EmployeeId { get; set; }
public int PageNumber { get; set; } = 1;
public int PageSize { get; set; } = 10;
}
