using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Interfaces;
using ERP.Domain.ValueObjects;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Commands.ProcessPayroll;
public class ProcessPayrollCommandHandler
    : IRequestHandler<ProcessPayrollCommand, Result<PayrollDto>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPayrollRepository _payrollRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    public ProcessPayrollCommandHandler(
        IEmployeeRepository employeeRepository,
        IPayrollRepository payrollRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _employeeRepository = employeeRepository;
        _payrollRepository = payrollRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }
public async Task<Result<PayrollDto>> Handle(
        ProcessPayrollCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);

        if (employee is null)
        {
            return Result<PayrollDto>.Failure(
                "Payroll.EmployeeNotFound",
                $"Employee with ID '{request.EmployeeId}' was not found.");
        }

        if (await _payrollRepository.ExistsForEmployeeInPeriodAsync(
                request.EmployeeId,
                request.PeriodStart,
                request.PeriodEnd,
                cancellationToken))
        {
            return Result<PayrollDto>.Failure(
                "Payroll.DuplicateForPeriod",
                $"A payroll record already exists for employee '{employee.FullName}' " +
                $"in the period {request.PeriodStart:yyyy-MM-dd} to {request.PeriodEnd:yyyy-MM-dd}.");
        }

        var period = new Period(request.PeriodStart, request.PeriodEnd);
        var baseSalary = employee.BaseSalary;
        var allowances = new Money(request.Allowances, request.Currency);
        var deductions = new Money(request.Deductions, request.Currency);

        Payroll payroll;
        try
        {
            payroll = new Payroll(
                request.EmployeeId,
                period,
                baseSalary,
                allowances,
                deductions,
                request.Notes);
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<PayrollDto>.Failure(ex.RuleName, ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result<PayrollDto>.Failure("Payroll.ValidationError", ex.Message);
        }

        try
        {
            payroll.Process(request.ProcessedBy);
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<PayrollDto>.Failure(ex.RuleName, ex.Message);
        }

        await _payrollRepository.AddAsync(payroll, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (payroll.DomainEvents.Count > 0)
        {
            await _domainEventDispatcher.DispatchAsync(payroll.DomainEvents, cancellationToken);
            payroll.ClearDomainEvents();
        }

        var dto = MapToDto(payroll, employee);

        return Result<PayrollDto>.Success(dto);
    }
private static PayrollDto MapToDto(Payroll payroll, Employee employee) => new()
    {
        Id = payroll.Id,
        EmployeeId = payroll.EmployeeId,
        EmployeeName = employee.FullName,
        Period = payroll.Period.ToString(),
        BaseSalary = payroll.BaseSalary.Amount,
        Allowances = payroll.Allowances.Amount,
        Deductions = payroll.Deductions.Amount,
        NetSalary = payroll.NetSalary.Amount,
        Status = payroll.Status,
        ProcessedDate = payroll.ProcessedDate
    };
}
