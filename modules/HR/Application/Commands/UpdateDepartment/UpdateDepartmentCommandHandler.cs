using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Interfaces;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Commands.UpdateDepartment;
public class UpdateDepartmentCommandHandler
    : IRequestHandler<UpdateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    public UpdateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }
public async Task<Result<DepartmentDto>> Handle(
        UpdateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var department = await _departmentRepository.GetByIdAsync(request.Id, cancellationToken);

        if (department is null)
        {
            return Result<DepartmentDto>.Failure(
                "Department.NotFound",
                $"Department with ID '{request.Id}' was not found.");
        }

        if (await _departmentRepository.NameExistsAsync(request.Name, request.Id, cancellationToken))
        {
            return Result<DepartmentDto>.Failure(
                "Department.NameAlreadyExists",
                $"Another department with name '{request.Name}' already exists.");
        }

        try
        {
            department.UpdateDetails(request.Name, request.Description);

            if (request.ManagerId.HasValue && request.ManagerId.Value != Guid.Empty)
            {
                department.AssignManager(request.ManagerId.Value);
            }
        }
        catch (ArgumentException ex)
        {
            return Result<DepartmentDto>.Failure("Department.ValidationError", ex.Message);
        }

        await _departmentRepository.UpdateAsync(department, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        department = await _departmentRepository.GetByIdAsync(request.Id, cancellationToken);

        var dto = MapToDto(department!);

        return Result<DepartmentDto>.Success(dto);
    }
private static DepartmentDto MapToDto(HR.Domain.Entities.Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Description = department.Description,
        ManagerId = department.ManagerId,
        ManagerName = department.Manager?.FullName,
        EmployeeCount = department.EmployeeCount
    };
}
