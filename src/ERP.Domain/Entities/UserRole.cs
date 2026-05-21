using ERP.Domain.Common;

namespace ERP.Domain.Entities;

// Join table for user-role many-to-many relationship
public class UserRole : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }
    public DateTime AssignedAt { get; private set; }

    // Navigation - optional, populated by EF
    public AppUser? User { get; private set; }
    public Role? Role { get; private set; }

    private UserRole() : base()
    {
    }

    public UserRole(Guid userId, Guid roleId) : base()
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(userId));

        if (roleId == Guid.Empty)
            throw new ArgumentException("Role ID is required.", nameof(roleId));

        UserId = userId;
        RoleId = roleId;
        AssignedAt = DateTime.UtcNow;
    }
}