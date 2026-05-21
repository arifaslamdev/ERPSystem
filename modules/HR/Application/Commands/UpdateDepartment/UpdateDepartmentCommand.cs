using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using MediatR;

namespace HR.Application.Commands.UpdateDepartment;
public class UpdateDepartmentCommand : IRequest<Result<DepartmentDto>>
{
public Guid Id { get; set; }
public string Name { get; set; } = string.Empty;
public string? Description { get; set; }
public Guid? ManagerId { get; set; }
}
