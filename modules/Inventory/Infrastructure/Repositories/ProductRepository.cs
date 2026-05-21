using System.Linq.Expressions;
using ERP.Domain.Enums;
using ERP.Domain.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;
public class ProductRepository : IProductRepository
{
    private readonly DbContext _dbContext;
    private readonly DbSet<Product> _dbSet;
    public ProductRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = dbContext.Set<Product>();
    }
public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.StockMovements)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .OrderBy(p => p.ProductCode)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(Product entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(Product entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbContext.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }
public Task DeleteAsync(Product entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(p => p.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<Product, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<Product, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _dbSet.CountAsync(cancellationToken)
            : await _dbSet.CountAsync(predicate, cancellationToken);
    }
public async Task<Product?> GetByCodeAsync(string productCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productCode))
            return null;

        var upperCode = productCode.Trim().ToUpperInvariant();

        return await _dbSet
            .Include(p => p.StockMovements)
            .FirstOrDefaultAsync(
                p => p.ProductCode == upperCode,
                cancellationToken);
    }
public async Task<IReadOnlyList<Product>> GetByCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.Category == category)
            .OrderBy(p => p.ProductCode)
            .ToListAsync(cancellationToken);
    }
public async Task<IReadOnlyList<Product>> GetReorderNeededAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.IsActive && p.CurrentStock <= p.ReorderLevel)
            .OrderBy(p => p.CurrentStock)
            .ThenBy(p => p.ProductCode)
            .ToListAsync(cancellationToken);
    }
public async Task<bool> CodeExistsAsync(string productCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productCode))
            return false;

        var upperCode = productCode.Trim().ToUpperInvariant();

        return await _dbSet
            .AnyAsync(p => p.ProductCode == upperCode, cancellationToken);
    }
}
