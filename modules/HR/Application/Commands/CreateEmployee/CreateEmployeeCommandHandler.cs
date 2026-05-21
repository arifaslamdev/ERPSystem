using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Interfaces;
using ERP.Domain.ValueObjects;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Commands.CreateEmployee;

// Performance: Could batch check code and email in one DB call instead of two
// TODO: Add caching for department lookup - departments change rarely
public class CreateEmployeeCommandHandler
    : IRequestHandler<CreateEmployeeCommand, Result<EmployeeDto>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    // Performance: Could batch check code and email in one DB call instead of two
    // TODO: Add caching for department lookup - departments change rarely
    public CreateEmployeeCommandHandler(
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }
public async Task<Result<EmployeeDto>> Handle(
        CreateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (await _employeeRepository.CodeExistsAsync(request.EmployeeCode, cancellationToken))
        {
            return Result<EmployeeDto>.Failure(
                "Employee.CodeAlreadyExists",
                $"An employee with code '{request.EmployeeCode}' already exists.");
        }

        if (await _employeeRepository.EmailExistsAsync(request.Email, cancellationToken: cancellationToken))
        {
            return Result<EmployeeDto>.Failure(
                "Employee.EmailAlreadyExists",
                $"An employee with email '{request.Email}' already exists.");
        }

        var baseSalary = new Money(request.BaseSalary, request.Currency);

        Address? address = null;
        if (!string.IsNullOrWhiteSpace(request.AddressStreet) &&
            !string.IsNullOrWhiteSpace(request.AddressCity) &&
            !string.IsNullOrWhiteSpace(request.AddressState) &&
            !string.IsNullOrWhiteSpace(request.AddressCountry) &&
            !string.IsNullOrWhiteSpace(request.AddressZipCode))
        {
            address = new Address(
                request.AddressStreet,
                request.AddressCity,
                request.AddressState,
                request.AddressCountry,
                request.AddressZipCode);
        }

        Employee employee;
        try
        {
            employee = new Employee(
                request.EmployeeCode,
                request.FirstName,
                request.LastName,
                request.Email,
                baseSalary,
                request.HireDate,
                request.Position,
                request.Phone,
                request.DepartmentId,
                address);
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<EmployeeDto>.Failure(ex.RuleName, ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result<EmployeeDto>.Failure("Employee.ValidationError", ex.Message);
        }

        await _employeeRepository.AddAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (employee.DomainEvents.Count > 0)
        {
            await _domainEventDispatcher.DispatchAsync(employee.DomainEvents, cancellationToken);
            employee.ClearDomainEvents();
        }

        var dto = MapToDto(employee);

        return Result<EmployeeDto>.Success(dto);
    }
private static EmployeeDto MapToDto(Employee employee) => new()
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
        // HACK: Returning Amount only - should return full Money object or structured salary data
        BaseSalary = employee.BaseSalary.Amount
    };

    // Old approach - keeping for reference until we're confident new approach works
    // private static EmployeeDto MapToDtoOld(Employee employee) => new EmployeeDto { ... };
}
