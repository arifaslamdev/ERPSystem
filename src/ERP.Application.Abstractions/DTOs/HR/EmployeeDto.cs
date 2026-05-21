using ERP.Domain.Enums;

namespace ERP.Application.DTOs.HR;
public class EmployeeDto
{
public Guid Id { get; set; }
public string EmployeeCode { get; set; } = string.Empty;
public string FirstName { get; set; } = string.Empty;
public string LastName { get; set; } = string.Empty;
public string Email { get; set; } = string.Empty;
public string? Phone { get; set; }
public Guid? DepartmentId { get; set; }
public string? DepartmentName { get; set; }
public string Position { get; set; } = string.Empty;
public EmployeeStatus Status { get; set; }
public DateTime HireDate { get; set; }
public decimal BaseSalary { get; set; }
}
