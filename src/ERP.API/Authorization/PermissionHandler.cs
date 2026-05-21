using ERP.Application.Interfaces;
using ERP.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ERP.API.Authorization;

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;
    private const string PermissionCachePrefix = "user:permissions:";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public PermissionHandler(
        IUserRepository userRepository,
        ICacheService cacheService)
    {
        _userRepository = userRepository;
        _cacheService = cacheService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        // Try to get cached permissions first
        var cacheKey = $"{PermissionCachePrefix}{userId}";
        var cachedRoles = await _cacheService.GetAsync<List<string>>(cacheKey);

        if (cachedRoles == null)
        {
            // Cache miss - fetch from database
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return;
            }

            // Get roles and cache them
            cachedRoles = user.Roles.Select(ur => ur.Role?.Name ?? string.Empty).ToList();
            await _cacheService.SetAsync(cacheKey, cachedRoles, CacheDuration);
        }

        // Check permission against cached roles
        if (HasPermission(cachedRoles, requirement.Permission))
        {
            context.Succeed(requirement);
        }
    }

    private static bool HasPermission(List<string> userRoles, string permission)
    {
        // Map permissions to roles - configurable in production
        return permission switch
        {
            // Finance permissions
            Permissions.FinanceRead => HasAnyRole(userRoles, "Admin", "Manager", "Employee"),
            Permissions.FinanceWrite => HasAnyRole(userRoles, "Admin", "Manager"),
            Permissions.FinancePost => HasAnyRole(userRoles, "Admin", "Manager"),
            Permissions.FinanceApprove => HasAnyRole(userRoles, "Admin"),

            // Inventory permissions
            Permissions.InventoryRead => HasAnyRole(userRoles, "Admin", "Manager", "Employee"),
            Permissions.InventoryWrite => HasAnyRole(userRoles, "Admin", "Manager"),
            Permissions.InventoryTransfer => HasAnyRole(userRoles, "Admin", "Manager"),

            // HR permissions
            Permissions.HRRead => HasAnyRole(userRoles, "Admin", "Manager"),
            Permissions.HRWrite => HasAnyRole(userRoles, "Admin", "Manager"),
            Permissions.HRPayroll => HasAnyRole(userRoles, "Admin"),

            // System permissions
            Permissions.ReportsView => HasAnyRole(userRoles, "Admin", "Manager"),
            Permissions.UsersManage => HasAnyRole(userRoles, "Admin"),
            Permissions.SettingsManage => HasAnyRole(userRoles, "Admin"),

            _ => false
        };
    }

    private static bool HasAnyRole(List<string> userRoles, params string[] allowedRoles)
    {
        return userRoles.Any(role => allowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase));
    }
}