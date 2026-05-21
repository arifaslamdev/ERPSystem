using System.Linq.Expressions;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Repositories;
public class JournalEntryRepository : IRepository<JournalEntry>
{
    private readonly DbContext _dbContext;
    private readonly DbSet<JournalEntry> _dbSet;
    public JournalEntryRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = dbContext.Set<JournalEntry>();
    }
public async Task<JournalEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(je => je.Lines)
                .ThenInclude(l => l.Account)
            .FirstOrDefaultAsync(je => je.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<JournalEntry>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(je => je.Lines)
            .OrderByDescending(je => je.EntryDate)
            .ThenBy(je => je.EntryNumber)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(JournalEntry entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(JournalEntry entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbContext.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }
public Task DeleteAsync(JournalEntry entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(je => je.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<JournalEntry, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<JournalEntry, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _dbSet.CountAsync(cancellationToken)
            : await _dbSet.CountAsync(predicate, cancellationToken);
    }
}