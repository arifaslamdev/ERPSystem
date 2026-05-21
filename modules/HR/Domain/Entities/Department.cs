using ERP.Domain.Common;
using ERP.Domain.Exceptions;

namespace HR.Domain.Entities;

// Department - simple organizational unit
public class Department : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public Guid? ManagerId { get; private set; }
    public Employee? Manager { get; private set; }
    public ICollection<Employee> Employees { get; private set; } = new List<Employee>();
    public bool IsActive { get; private set; }

    // FIXME: EmployeeCount hits DB if not loaded - should be int without navigation
    public int EmployeeCount => Employees.Count;

    private Department() : base()
    {
        Name = string.Empty;
    }

    public Department(string name, string? description = null, Guid? managerId = null) : base()
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Department name is required.", nameof(name));

        Name = name.Trim();
        Description = description?.Trim();
        ManagerId = managerId;
        IsActive = true;
    }

    public void UpdateDetails(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Department name is required.", nameof(name));

        Name = name.Trim();
        Description = description?.Trim();
        MarkAsUpdated();
    }

    public void AssignManager(Guid managerId)
    {
        // Note: We don't validate that manager exists here
        // Validation at application layer is enough for now
        if (managerId == Guid.Empty)
            throw new ArgumentException("Manager ID is required.", nameof(managerId));

        ManagerId = managerId;
        MarkAsUpdated();
    }

    public void Activate()
    {
        // Skip check if already active - idempotent is nicer
        if (IsActive) return;

        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        // Check for employees first
        if (Employees.Count > 0)
            throw new BusinessRuleViolationException(
                "Department.HasEmployees",
                "Cannot deactivate department with active employees.");

        IsActive = false;
        MarkAsUpdated();
    }
}