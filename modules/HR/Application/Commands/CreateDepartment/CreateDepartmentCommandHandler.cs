using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Interfaces;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Commands.CreateDepartment;
public class CreateDepartmentCommandHandler
    : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    public CreateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }
public async Task<Result<DepartmentDto>> Handle(
        CreateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (await _departmentRepository.NameExistsAsync(request.Name, cancellationToken: cancellationToken))
        {
            return Result<DepartmentDto>.Failure(
                "Department.NameAlreadyExists",
                $"A department with name '{request.Name}' already exists.");
        }

        Department department;
        try
        {
            department = new Department(
                request.Name,
                request.Description,
                request.ManagerId);
        }
        catch (ArgumentException ex)
        {
            return Result<DepartmentDto>.Failure("Department.ValidationError", ex.Message);
        }

        await _departmentRepository.AddAsync(department, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = MapToDto(department);

        return Result<DepartmentDto>.Success(dto);
    }
private static DepartmentDto MapToDto(Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Description = department.Description,
        ManagerId = department.ManagerId,
        ManagerName = department.Manager?.FullName,
        EmployeeCount = department.EmployeeCount
    };
}
