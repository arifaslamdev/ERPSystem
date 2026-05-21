using System.Linq.Expressions;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly DbContext _context;

    public AuditLogRepository(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<AuditLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLog>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>()
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLog>> GetByUserIdAsync(Guid userId, int count = 50, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLog>> GetByEntityAsync(string entityName, string entityId, int count = 50, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>()
            .Where(a => a.EntityName == entityName && a.EntityId == entityId)
            .OrderByDescending(a => a.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLog>> GetByDateRangeAsync(DateTime from, DateTime to, int count = 100, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>()
            .Where(a => a.CreatedAt >= from && a.CreatedAt <= to)
            .OrderByDescending(a => a.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLog>> GetFailedLoginAttemptsAsync(string email, int count = 10, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>()
            .Where(a => a.EntityName == "Authentication"
                     && a.EntityId == email
                     && a.Action == "LoginFailed")
            .OrderByDescending(a => a.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(AuditLog entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<AuditLog>().AddAsync(entity, cancellationToken);
    }

    public Task UpdateAsync(AuditLog entity, CancellationToken cancellationToken = default)
    {
        _context.Set<AuditLog>().Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(AuditLog entity, CancellationToken cancellationToken = default)
    {
        _context.Set<AuditLog>().Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>().AnyAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<AuditLog, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AuditLog>().AnyAsync(predicate, cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<AuditLog, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _context.Set<AuditLog>().CountAsync(cancellationToken)
            : await _context.Set<AuditLog>().CountAsync(predicate, cancellationToken);
    }
}
