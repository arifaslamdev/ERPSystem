namespace ERP.Application.DTOs.HR;
public sealed record CreateEmployeeRequest
{
public string EmployeeCode { get; set; } = string.Empty;
public string FirstName { get; set; } = string.Empty;
public string LastName { get; set; } = string.Empty;
public string Email { get; set; } = string.Empty;
public string? Phone { get; set; }
public Guid? DepartmentId { get; set; }
public string Position { get; set; } = string.Empty;
public DateTime HireDate { get; set; }
public decimal BaseSalary { get; set; }
public AddressDto Address { get; set; } = new();
public string Currency { get; set; } = "USD";
}
public sealed record AddressDto
{
public string Street { get; set; } = string.Empty;
public string City { get; set; } = string.Empty;
public string State { get; set; } = string.Empty;
public string Country { get; set; } = string.Empty;
public string ZipCode { get; set; } = string.Empty;
}
