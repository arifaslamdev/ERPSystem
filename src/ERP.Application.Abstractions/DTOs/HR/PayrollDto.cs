using ERP.Domain.Enums;

namespace ERP.Application.DTOs.HR;
public class PayrollDto
{
public Guid Id { get; set; }
public Guid EmployeeId { get; set; }
public string EmployeeName { get; set; } = string.Empty;
public string Period { get; set; } = string.Empty;
public decimal BaseSalary { get; set; }
public decimal Allowances { get; set; }
public decimal Deductions { get; set; }
public decimal NetSalary { get; set; }
public PayrollStatus Status { get; set; }
public DateTime? ProcessedDate { get; set; }
}
