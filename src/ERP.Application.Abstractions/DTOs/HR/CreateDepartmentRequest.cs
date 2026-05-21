namespace ERP.Application.DTOs.HR;
public class CreateDepartmentRequest
{
public string Name { get; set; } = string.Empty;
public string? Description { get; set; }
public Guid? ManagerId { get; set; }
}
