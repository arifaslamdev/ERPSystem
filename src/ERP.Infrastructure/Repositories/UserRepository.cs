using System.Linq.Expressions;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;
public class UserRepository : IUserRepository
{
    private readonly DbContext _context;

    public UserRepository(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
public async Task<AppUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AppUser>()
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<AppUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<AppUser>()
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .ToListAsync(cancellationToken);
    }
public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _context.Set<AppUser>()
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
    }
public async Task<AppUser?> GetByEmailWithRolesAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _context.Set<AppUser>()
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
    }
public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _context.Set<AppUser>()
            .AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
    }
public async Task<bool> ExistsByEmailExcludingUserAsync(string email, Guid excludeUserId, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _context.Set<AppUser>()
            .AnyAsync(u => u.Email == normalizedEmail && u.Id != excludeUserId, cancellationToken);
    }
public async Task<IReadOnlyList<AppUser>> GetByRoleAsync(string roleName, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AppUser>()
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .Where(u => u.Roles.Any(ur => ur.Role != null && ur.Role.Name == roleName))
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(AppUser entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<AppUser>().AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(AppUser entity, CancellationToken cancellationToken = default)
    {
        _context.Set<AppUser>().Update(entity);
        return Task.CompletedTask;
    }
public Task DeleteAsync(AppUser entity, CancellationToken cancellationToken = default)
    {
        _context.Set<AppUser>().Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AppUser>().AnyAsync(u => u.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<AppUser, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AppUser>().AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<AppUser, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _context.Set<AppUser>().CountAsync(cancellationToken)
            : await _context.Set<AppUser>().CountAsync(predicate, cancellationToken);
    }
}
