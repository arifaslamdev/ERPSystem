using System.Linq.Expressions;
using ERP.Domain.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;
public class WarehouseRepository : IWarehouseRepository
{
    private readonly DbContext _dbContext;
    private readonly DbSet<Warehouse> _dbSet;
    public WarehouseRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = dbContext.Set<Warehouse>();
    }
public async Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .OrderBy(w => w.Code)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(Warehouse entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(Warehouse entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbContext.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }
public Task DeleteAsync(Warehouse entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(w => w.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<Warehouse, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<Warehouse, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _dbSet.CountAsync(cancellationToken)
            : await _dbSet.CountAsync(predicate, cancellationToken);
    }
public async Task<Warehouse?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            return null;

        var upperCode = code.Trim().ToUpperInvariant();

        return await _dbSet
            .FirstOrDefaultAsync(
                w => w.Code == upperCode,
                cancellationToken);
    }
public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        var upperCode = code.Trim().ToUpperInvariant();

        return await _dbSet
            .Where(w => w.Code == upperCode)
            .Where(w => !excludeId.HasValue || w.Id != excludeId.Value)
            .AnyAsync(cancellationToken);
    }
}
