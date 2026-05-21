using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Common;
using ERP.Domain.Enums;
using MediatR;

namespace HR.Application.Queries.GetEmployees;
public class GetEmployeesQuery : IRequest<Result<PagedResult<EmployeeDto>>>
{
public int PageNumber { get; set; } = 1;
public int PageSize { get; set; } = 10;
public Guid? DepartmentId { get; set; }
public EmployeeStatus? Status { get; set; }
public string? SearchTerm { get; set; }
}
