using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using MediatR;

namespace HR.Application.Commands.CreateEmployee;
public class CreateEmployeeCommand : IRequest<Result<EmployeeDto>>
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
public string Currency { get; set; } = "USD";
public string? AddressStreet { get; set; }
public string? AddressCity { get; set; }
public string? AddressState { get; set; }
public string? AddressCountry { get; set; }
public string? AddressZipCode { get; set; }
}
