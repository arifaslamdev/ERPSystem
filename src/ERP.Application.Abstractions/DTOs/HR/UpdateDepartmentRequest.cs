namespace ERP.Application.DTOs.HR;
public class UpdateDepartmentRequest
{
public Guid Id { get; set; }
public string Name { get; set; } = string.Empty;
public string? Description { get; set; }
public Guid? ManagerId { get; set; }
}
