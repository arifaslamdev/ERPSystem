using ERP.Domain.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;
public class StockMovementRepository
{
    private readonly DbContext _dbContext;
    private readonly DbSet<StockMovement> _dbSet;
    public StockMovementRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = dbContext.Set<StockMovement>();
    }
public async Task<StockMovement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(sm => sm.Product)
            .FirstOrDefaultAsync(sm => sm.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<StockMovement>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(sm => sm.Product)
            .OrderByDescending(sm => sm.MovementDate)
            .ToListAsync(cancellationToken);
    }
public async Task<IReadOnlyList<StockMovement>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(sm => sm.Product)
            .Where(sm => sm.ProductId == productId)
            .OrderByDescending(sm => sm.MovementDate)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(StockMovement entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity, cancellationToken);
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(sm => sm.Id == id, cancellationToken);
    }
}
