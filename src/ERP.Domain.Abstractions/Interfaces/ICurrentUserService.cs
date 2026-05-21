namespace ERP.Domain.Abstractions.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    bool HasRole(string roleName);
    bool HasAnyRole(params string[] roleNames);
}