using ERP.Domain.Enums;

namespace ERP.Application.DTOs.HR;
public class UpdateEmployeeRequest
{
public Guid Id { get; set; }
public string FirstName { get; set; } = string.Empty;
public string LastName { get; set; } = string.Empty;
public string Email { get; set; } = string.Empty;
public string? Phone { get; set; }
public Guid? DepartmentId { get; set; }
public string Position { get; set; } = string.Empty;
public EmployeeStatus Status { get; set; }
public decimal BaseSalary { get; set; }
public AddressDto Address { get; set; } = new();
public string Currency { get; set; } = "USD";
}
