namespace ERP.Application.DTOs.HR;
public class ProcessPayrollRequest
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
