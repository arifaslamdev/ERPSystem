using ERP.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace ERP.API.Authorization;

public class PermissionClaimsTransformation : IClaimsTransformation
{
    private readonly IUserRepository _userRepository;

    public PermissionClaimsTransformation(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return principal;
        }

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || !user.IsActive)
        {
            return principal;
        }

        var claimsIdentity = (ClaimsIdentity)principal.Identity!;
        var permissions = GetPermissions(user);

        foreach (var permission in permissions)
        {
            // Add each permission as a claim if not already present
            if (!claimsIdentity.HasClaim(ClaimTypes.Role, permission))
            {
                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, permission));
            }
        }

        return principal;
    }

    private static IEnumerable<string> GetPermissions(Domain.Entities.AppUser user)
    {
        var permissions = new List<string>();

        if (user.HasRole("Admin"))
        {
            permissions.AddRange(new[]
            {
                Permissions.FinanceRead, Permissions.FinanceWrite, Permissions.FinancePost, Permissions.FinanceApprove,
                Permissions.InventoryRead, Permissions.InventoryWrite, Permissions.InventoryTransfer,
                Permissions.HRRead, Permissions.HRWrite, Permissions.HRPayroll,
                Permissions.ReportsView, Permissions.UsersManage, Permissions.SettingsManage
            });
        }
        else if (user.HasRole("Manager"))
        {
            permissions.AddRange(new[]
            {
                Permissions.FinanceRead, Permissions.FinanceWrite,
                Permissions.InventoryRead, Permissions.InventoryWrite, Permissions.InventoryTransfer,
                Permissions.HRRead, Permissions.HRWrite,
                Permissions.ReportsView
            });
        }
        else if (user.HasRole("Employee"))
        {
            permissions.AddRange(new[]
            {
                Permissions.FinanceRead,
                Permissions.InventoryRead
            });
        }

        return permissions.Distinct();
    }
}
