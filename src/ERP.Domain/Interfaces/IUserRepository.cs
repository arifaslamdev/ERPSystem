using ERP.Domain.Entities;

namespace ERP.Domain.Interfaces;

public interface IUserRepository : IRepository<AppUser>
{
    Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<AppUser?> GetByEmailWithRolesAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailExcludingUserAsync(string email, Guid excludeUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppUser>> GetByRoleAsync(string roleName, CancellationToken cancellationToken = default);
}