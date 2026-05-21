using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using MediatR;

namespace HR.Application.Queries.GetDepartmentById;

public record GetDepartmentByIdQuery(Guid Id) : IRequest<Result<DepartmentDto>>;