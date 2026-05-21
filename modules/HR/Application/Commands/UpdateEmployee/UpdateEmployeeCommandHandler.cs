using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Interfaces;
using ERP.Domain.ValueObjects;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Commands.UpdateEmployee;
public class UpdateEmployeeCommandHandler
    : IRequestHandler<UpdateEmployeeCommand, Result<EmployeeDto>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;
    public UpdateEmployeeCommandHandler(
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }
public async Task<Result<EmployeeDto>> Handle(
        UpdateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var employee = await _employeeRepository.GetByIdAsync(request.Id, cancellationToken);

        if (employee is null)
        {
            return Result<EmployeeDto>.Failure(
                "Employee.NotFound",
                $"Employee with ID '{request.Id}' was not found.");
        }

        if (await _employeeRepository.EmailExistsAsync(request.Email, request.Id, cancellationToken))
        {
            return Result<EmployeeDto>.Failure(
                "Employee.EmailAlreadyExists",
                $"Another employee with email '{request.Email}' already exists.");
        }

        try
        {
            employee.UpdateContactInfo(request.Email, request.Phone);
            employee.UpdatePosition(request.Position);

            var newSalary = new Money(request.BaseSalary, request.Currency);
            employee.UpdateSalary(newSalary);

            if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
            {
                employee.ChangeDepartment(request.DepartmentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.AddressStreet) &&
                !string.IsNullOrWhiteSpace(request.AddressCity) &&
                !string.IsNullOrWhiteSpace(request.AddressState) &&
                !string.IsNullOrWhiteSpace(request.AddressCountry) &&
                !string.IsNullOrWhiteSpace(request.AddressZipCode))
            {
                var address = new Address(
                    request.AddressStreet,
                    request.AddressCity,
                    request.AddressState,
                    request.AddressCountry,
                    request.AddressZipCode);
                employee.UpdateAddress(address);
            }

            if (request.Status == ERP.Domain.Enums.EmployeeStatus.Terminated &&
                employee.Status != ERP.Domain.Enums.EmployeeStatus.Terminated)
            {
                employee.Terminate(DateTime.UtcNow);
            }
            else if (request.Status == ERP.Domain.Enums.EmployeeStatus.Active &&
                     employee.Status == ERP.Domain.Enums.EmployeeStatus.Terminated)
            {
                employee.Reactivate();
            }
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<EmployeeDto>.Failure(ex.RuleName, ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result<EmployeeDto>.Failure("Employee.ValidationError", ex.Message);
        }

        await _employeeRepository.UpdateAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = MapToDto(employee);

        return Result<EmployeeDto>.Success(dto);
    }
private static EmployeeDto MapToDto(HR.Domain.Entities.Employee employee) => new()
    {
        Id = employee.Id,
        EmployeeCode = employee.EmployeeCode,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        Email = employee.Email,
        Phone = employee.Phone,
        DepartmentId = employee.DepartmentId,
        DepartmentName = employee.Department?.Name,
        Position = employee.Position,
        Status = employee.Status,
        HireDate = employee.HireDate,
        BaseSalary = employee.BaseSalary.Amount
    };
}
