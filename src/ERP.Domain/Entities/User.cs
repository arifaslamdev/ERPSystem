using System.Text.RegularExpressions;
using ERP.Domain.Common;
using ERP.Domain.Exceptions;

namespace ERP.Domain.Entities;

// TODO @dev: Consider adding password history to prevent reuse (security audit 2025)
// HACK: Refresh token rotation not fully tested with load balancers
public class AppUser : BaseEntity, IAggregateRoot
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly List<UserRole> _roles = [];
    private readonly List<RefreshToken> _refreshTokens = [];

    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public new DateTime CreatedAt { get; private set; }
    public new DateTime UpdatedAt { get; private set; }
    public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public string FullName => $"{FirstName} {LastName}";

    // ORM-required parameterless constructor
    private AppUser() : base()
    {
        Email = string.Empty;
        PasswordHash = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
    }

    public AppUser(
        string email,
        string passwordHash,
        string firstName,
        string lastName) : base()
    {
        ValidateEmail(email);
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new BusinessRuleViolationException(
                "AUTH.EMPTY_PASSWORD",
                "Password cannot be empty, even for tests.");

        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new BusinessRuleViolationException(
                "AUTH.EMPTY_PASSWORD",
                "Password is required.");

        PasswordHash = newPasswordHash;
        MarkAsUpdated();
    }

    public void UpdateProfile(string firstName, string lastName)
    {
        if (!string.IsNullOrWhiteSpace(firstName))
            FirstName = firstName.Trim();

        if (!string.IsNullOrWhiteSpace(lastName))
            LastName = lastName.Trim();

        MarkAsUpdated();
    }

    public void ChangeEmail(string newEmail)
    {
        ValidateEmail(newEmail);
        Email = newEmail.Trim().ToLowerInvariant();
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        if (!IsActive)
            return; // already inactive - no need to throw

        IsActive = false;
        MarkAsUpdated();
    }

    public void Reactivate()
    {
        if (IsActive)
            return;

        IsActive = true;
        MarkAsUpdated();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        MarkAsUpdated();
    }

    public bool HasRole(string roleName)
    {
        return _roles.Any(r => r.Role.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));
    }

    public bool HasAnyRole(params string[] roleNames)
    {
        return _roles.Any(r => roleNames.Any(name =>
            r.Role.Name.Equals(name, StringComparison.OrdinalIgnoreCase)));
    }

    public bool IsAdmin() => HasRole("Admin");
    public bool IsManager() => HasRole("Manager");

    // NOTE: Role validation happens at the service layer to avoid circular deps
    public void AddRole(Role role)
    {
        if (_roles.Any(r => r.RoleId == role.Id))
            return; // silent fail - already has role

        var userRole = new UserRole(Id, role.Id);
        _roles.Add(userRole);
        MarkAsUpdated();
    }

    public void RemoveRole(string roleName)
    {
        var userRole = _roles.FirstOrDefault(r =>
            r.Role.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));

        if (userRole is null)
            throw new BusinessRuleViolationException(
                "AUTH.ROLE_NOT_FOUND",
                $"User doesn't have role '{roleName}'.");

        _roles.Remove(userRole);
        MarkAsUpdated();
    }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new BusinessRuleViolationException(
                "AUTH.EMPTY_EMAIL",
                "Email is required.");

        if (!EmailRegex.IsMatch(email))
            throw new BusinessRuleViolationException(
                "AUTH.INVALID_EMAIL",
                $"'{email}' doesn't look like a valid email address.");
    }
}