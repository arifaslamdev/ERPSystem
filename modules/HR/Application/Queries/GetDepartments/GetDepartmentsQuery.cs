using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Common;
using MediatR;

namespace HR.Application.Queries.GetDepartments;
public class GetDepartmentsQuery : IRequest<Result<PagedResult<DepartmentDto>>>
{
public int PageNumber { get; set; } = 1;
public int PageSize { get; set; } = 10;
public string? SearchTerm { get; set; }
}
