using System.Linq.Expressions;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;
public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly DbContext _context;

    public RefreshTokenRepository(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
public async Task<RefreshToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>()
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<RefreshToken>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>()
            .Include(rt => rt.User)
            .ToListAsync(cancellationToken);
    }
public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>()
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
    }
public async Task<RefreshToken?> GetByTokenWithUserAsync(string token, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>()
            .Include(rt => rt.User)
            .ThenInclude(u => u!.Roles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
    }
public async Task<IReadOnlyList<RefreshToken>> GetActiveTokensByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Set<RefreshToken>()
            .Where(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiresAt > now)
            .ToListAsync(cancellationToken);
    }
public async Task<IReadOnlyList<RefreshToken>> GetByTokenFamilyAsync(string tokenFamily, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>()
            .Where(rt => rt.TokenFamily == tokenFamily)
            .ToListAsync(cancellationToken);
    }
public async Task<int> RevokeAllUserTokensAsync(Guid userId, string reason, CancellationToken cancellationToken = default)
    {
        var tokens = await _context.Set<RefreshToken>()
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            token.Revoke(reason);
        }

        return tokens.Count;
    }
public async Task<int> RevokeTokenFamilyAsync(string tokenFamily, string reason, CancellationToken cancellationToken = default)
    {
        var tokens = await _context.Set<RefreshToken>()
            .Where(rt => rt.TokenFamily == tokenFamily && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            token.Revoke(reason);
        }

        return tokens.Count;
    }
public async Task<int> DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>()
            .Where(rt => rt.ExpiresAt < DateTime.UtcNow)
            .ExecuteDeleteAsync(cancellationToken);
    }
public async Task AddAsync(RefreshToken entity, CancellationToken cancellationToken = default)
    {
        await _context.Set<RefreshToken>().AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(RefreshToken entity, CancellationToken cancellationToken = default)
    {
        _context.Set<RefreshToken>().Update(entity);
        return Task.CompletedTask;
    }
public Task DeleteAsync(RefreshToken entity, CancellationToken cancellationToken = default)
    {
        _context.Set<RefreshToken>().Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>().AnyAsync(rt => rt.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<RefreshToken, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RefreshToken>().AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<RefreshToken, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _context.Set<RefreshToken>().CountAsync(cancellationToken)
            : await _context.Set<RefreshToken>().CountAsync(predicate, cancellationToken);
    }
}
