using ERP.Domain.Enums;

namespace ERP.Domain.Events;
public class EmployeeCreatedEvent : DomainEventBase
{
public Guid EmployeeId { get; }
public string EmployeeCode { get; }
public string FullName { get; }
public Guid DepartmentId { get; }
public EmployeeStatus Status { get; }
public string CreatedBy { get; }
    public EmployeeCreatedEvent(
        Guid employeeId,
        string employeeCode,
        string fullName,
        Guid departmentId,
        EmployeeStatus status,
        string createdBy)
    {
        if (employeeId == Guid.Empty)
            throw new ArgumentException("Employee ID cannot be empty.", nameof(employeeId));
        ArgumentNullException.ThrowIfNull(employeeCode);
        ArgumentNullException.ThrowIfNull(fullName);
        ArgumentNullException.ThrowIfNull(createdBy);

        EmployeeId = employeeId;
        EmployeeCode = employeeCode;
        FullName = fullName;
        DepartmentId = departmentId;
        Status = status;
        CreatedBy = createdBy;
    }
}
