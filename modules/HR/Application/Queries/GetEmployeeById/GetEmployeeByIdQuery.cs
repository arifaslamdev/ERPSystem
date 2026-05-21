using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using MediatR;

namespace HR.Application.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(Guid Id) : IRequest<Result<EmployeeDto>>;