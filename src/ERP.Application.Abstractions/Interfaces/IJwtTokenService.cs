using System.Security.Claims;

namespace ERP.Application.Interfaces;
public interface IJwtTokenService
{
    string GenerateToken(
        string userId,
        string email,
        IReadOnlyList<string> roles,
        IEnumerable<Claim>? additionalClaims = null);
    string GenerateRefreshToken(string userId);
    ClaimsPrincipal? ValidateToken(string token);
    string? GetUserIdFromToken(string token);
}
