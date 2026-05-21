using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using MediatR;

namespace HR.Application.Commands.CreateDepartment;
public class CreateDepartmentCommand : IRequest<Result<DepartmentDto>>
{
public string Name { get; set; } = string.Empty;
public string? Description { get; set; }
public Guid? ManagerId { get; set; }
}
