using ERP.Domain.Entities;

namespace ERP.Domain.Interfaces;
public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<RefreshToken?> GetByTokenWithUserAsync(string token, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RefreshToken>> GetActiveTokensByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RefreshToken>> GetByTokenFamilyAsync(string tokenFamily, CancellationToken cancellationToken = default);
    Task<int> RevokeAllUserTokensAsync(Guid userId, string reason, CancellationToken cancellationToken = default);
    Task<int> RevokeTokenFamilyAsync(string tokenFamily, string reason, CancellationToken cancellationToken = default);
    Task<int> DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}