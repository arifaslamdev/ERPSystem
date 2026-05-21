using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Common;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Queries.GetPayrollsByEmployee;
public class GetPayrollsByEmployeeQueryHandler
    : IRequestHandler<GetPayrollsByEmployeeQuery, Result<PagedResult<PayrollDto>>>
{
    private readonly IPayrollRepository _payrollRepository;
    public GetPayrollsByEmployeeQueryHandler(IPayrollRepository payrollRepository)
    {
        _payrollRepository = payrollRepository;
    }
public async Task<Result<PagedResult<PayrollDto>>> Handle(
        GetPayrollsByEmployeeQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.EmployeeId == Guid.Empty)
        {
            return Result<PagedResult<PayrollDto>>.Failure(
                "Payroll.InvalidEmployeeId",
                "Employee ID cannot be empty.");
        }

        // Get all payroll records for the employee
        var payrolls = await _payrollRepository.GetByEmployeeIdAsync(
            request.EmployeeId, cancellationToken);

        // Get total count
        var totalCount = payrolls.Count;

        // Apply pagination
        var pagedItems = payrolls
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        // Map to DTOs
        var dtos = pagedItems.Select(MapToDto).ToList();

        var result = new PagedResult<PayrollDto>(
            dtos,
            totalCount,
            request.PageNumber,
            request.PageSize);

        return Result<PagedResult<PayrollDto>>.Success(result);
    }
private static PayrollDto MapToDto(Payroll payroll) => new()
    {
        Id = payroll.Id,
        EmployeeId = payroll.EmployeeId,
        EmployeeName = payroll.Employee?.FullName ?? string.Empty,
        Period = payroll.Period.ToString(),
        BaseSalary = payroll.BaseSalary.Amount,
        Allowances = payroll.Allowances.Amount,
        Deductions = payroll.Deductions.Amount,
        NetSalary = payroll.NetSalary.Amount,
        Status = payroll.Status,
        ProcessedDate = payroll.ProcessedDate
    };
}
