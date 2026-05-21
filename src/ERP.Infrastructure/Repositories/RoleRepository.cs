using System.Linq.Expressions;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;
public class RoleRepository : IRoleRepository
{
    private readonly DbContext _context;

    public RoleRepository(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
public async Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Role>()
            .Include(r => r.UserRoles)
            .ThenInclude(ur => ur.User)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Role>()
            .Include(r => r.UserRoles)
            .ToListAsync(cancellationToken);
    }
public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();
        return await _context.Set<Role>()
            .FirstOrDefaultAsync(r => r.Name == normalizedName, cancellationToken);
    }
public async Task<Role?> GetByNameWithUsersAsync(string name, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();
        return await _context.Set<Role>()
            .Include(r => r.UserRoles)
            .ThenInclude(ur => ur.User)
            .FirstOrDefaultAsync(r => r.Name == normalizedName, cancellationToken);
    }
public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();
        return await _context.Set<Role>()
            .AnyAsync(r => r.Name == normalizedName, cancellationToken);
    }
public async Task<IReadOnlyList<Role>> GetSystemRolesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Role>()
            .Where(r => r.IsSystemRole)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(Role entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<Role>().AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(Role entity, CancellationToken cancellationToken = default)
    {
        _context.Set<Role>().Update(entity);
        return Task.CompletedTask;
    }
public Task DeleteAsync(Role entity, CancellationToken cancellationToken = default)
    {
        _context.Set<Role>().Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Role>().AnyAsync(r => r.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<Role, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Role>().AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<Role, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _context.Set<Role>().CountAsync(cancellationToken)
            : await _context.Set<Role>().CountAsync(predicate, cancellationToken);
    }
}
