using System.Linq.Expressions;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Repositories;
public class DepartmentRepository : IDepartmentRepository
{
    private readonly DbContext _dbContext;
    private readonly DbSet<Department> _dbSet;
    public DepartmentRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = dbContext.Set<Department>();
    }
public async Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Employees)
            .Include(d => d.Manager)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<Department>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Manager)
            .Include(d => d.Employees)
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(Department entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(Department entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbContext.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }
public Task DeleteAsync(Department entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(d => d.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<Department, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<Department, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _dbSet.CountAsync(cancellationToken)
            : await _dbSet.CountAsync(predicate, cancellationToken);
    }
public async Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Department name cannot be null or empty.", nameof(name));

        return await _dbSet
            .Include(d => d.Employees)
            .Include(d => d.Manager)
            .FirstOrDefaultAsync(
                d => d.Name == name.Trim(),
                cancellationToken);
    }
public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var normalizedName = name.Trim();

        return excludeId.HasValue
            ? await _dbSet.AnyAsync(
                d => d.Name == normalizedName && d.Id != excludeId.Value,
                cancellationToken)
            : await _dbSet.AnyAsync(
                d => d.Name == normalizedName,
                cancellationToken);
    }
}