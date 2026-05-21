namespace ERP.Domain.Events;
public class PayrollProcessedEvent : DomainEventBase
{
public Guid PayrollId { get; }
public string Period { get; }
public decimal TotalGrossAmount { get; }
public decimal TotalNetAmount { get; }
public decimal TotalDeductions { get; }
public int EmployeeCount { get; }
public string ProcessedBy { get; }
    public PayrollProcessedEvent(
        Guid payrollId,
        string period,
        decimal totalGrossAmount,
        decimal totalNetAmount,
        decimal totalDeductions,
        int employeeCount,
        string processedBy)
    {
        if (payrollId == Guid.Empty)
            throw new ArgumentException("Payroll ID cannot be empty.", nameof(payrollId));
        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(processedBy);
        if (employeeCount < 0)
            throw new ArgumentOutOfRangeException(nameof(employeeCount), "Employee count cannot be negative.");

        PayrollId = payrollId;
        Period = period;
        TotalGrossAmount = totalGrossAmount;
        TotalNetAmount = totalNetAmount;
        TotalDeductions = totalDeductions;
        EmployeeCount = employeeCount;
        ProcessedBy = processedBy;
    }
}
