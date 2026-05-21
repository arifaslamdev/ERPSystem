using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Queries.GetEmployeeById;

public class GetEmployeeByIdQueryHandler
    : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDto>>
{
    private readonly IEmployeeRepository _repository;

    public GetEmployeeByIdQueryHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<EmployeeDto>> Handle(
        GetEmployeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (employee is null)
        {
            return Result<EmployeeDto>.Failure(
                "Employee.NotFound",
                $"Employee with ID '{request.Id}' was not found.");
        }

        var dto = new EmployeeDto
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

        return Result<EmployeeDto>.Success(dto);
    }
}