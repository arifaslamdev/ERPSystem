using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Interfaces;
using HR.Domain.Entities;
using MediatR;

namespace HR.Application.Queries.GetDepartmentById;

public class GetDepartmentByIdQueryHandler
    : IRequestHandler<GetDepartmentByIdQuery, Result<DepartmentDto>>
{
    private readonly IRepository<Department> _repository;

    public GetDepartmentByIdQueryHandler(IRepository<Department> repository)
    {
        _repository = repository;
    }

    public async Task<Result<DepartmentDto>> Handle(
        GetDepartmentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (department is null)
        {
            return Result<DepartmentDto>.Failure(
                "Department.NotFound",
                $"Department with ID '{request.Id}' was not found.");
        }

        var dto = new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            ManagerId = department.ManagerId,
            ManagerName = department.Manager?.FullName,
            EmployeeCount = department.Employees?.Count ?? 0
        };

        return Result<DepartmentDto>.Success(dto);
    }
}