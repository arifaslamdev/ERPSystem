using ERP.Domain.Common;

namespace ERP.Domain.Entities;

// Simple role entity - mainly used for authorization checks
public class Role : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public bool IsSystemRole { get; private set; }

    private readonly List<UserRole> _userRoles = [];
    public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

    // ORM needs this
    private Role() : base()
    {
        Name = string.Empty;
    }

    public Role(string name, string? description = null, bool isSystemRole = false) : base()
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required.", nameof(name));

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        IsSystemRole = isSystemRole;
    }

    public void SetDescription(string? description)
    {
        Description = description?.Trim();
        MarkAsUpdated();
    }

    // Factory methods for system roles - keeps role creation in one place
    public static Role Admin() => new("Admin", "Full system access", true);
    public static Role Manager() => new("Manager", "Elevated access for dept heads", true);
    public static Role Employee() => new("Employee", "Basic access", true);
}