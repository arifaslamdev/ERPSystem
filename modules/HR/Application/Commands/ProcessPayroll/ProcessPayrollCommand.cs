using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using MediatR;

namespace HR.Application.Commands.ProcessPayroll;
public class ProcessPayrollCommand : IRequest<Result<PayrollDto>>
{
public Guid EmployeeId { get; set; }
public DateTime PeriodStart { get; set; }
public DateTime PeriodEnd { get; set; }
public decimal Allowances { get; set; }
public decimal Deductions { get; set; }
public string Currency { get; set; } = "USD";
public string? Notes { get; set; }
public Guid ProcessedBy { get; set; }
}
