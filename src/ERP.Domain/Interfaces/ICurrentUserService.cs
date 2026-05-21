namespace ERP.Domain.Interfaces;
public interface ICurrentUserService
{
string? UserId { get; }
string? UserName { get; }
string? Email { get; }
IReadOnlyList<string> Roles { get; }
bool IsAuthenticated { get; }
}
