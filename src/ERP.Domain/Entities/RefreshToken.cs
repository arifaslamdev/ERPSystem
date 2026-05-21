using ERP.Domain.Common;

namespace ERP.Domain.Entities;

// Refresh token for JWT auth - supports token rotation for security
public class RefreshToken : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; }
    public string TokenFamily { get; private set; }
    public bool IsRevoked { get; private set; }
    public string? RevokedReason { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public string? CreatedByIp { get; private set; }
    public string? UserAgent { get; private set; }

    // Navigation
    public AppUser? User { get; private set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsExpired && !IsRevoked;

    // ORM constructor
    private RefreshToken() : base()
    {
        Token = string.Empty;
        TokenFamily = string.Empty;
    }

    public RefreshToken(
        Guid userId,
        string token,
        string tokenFamily,
        DateTime expiresAt,
        string? createdByIp = null,
        string? userAgent = null) : base()
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID required.", nameof(userId));

        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Token value required.", nameof(token));

        if (string.IsNullOrWhiteSpace(tokenFamily))
            throw new ArgumentException("Token family required for rotation tracking.", nameof(tokenFamily));

        if (expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Expiration must be in the future.", nameof(expiresAt));

        UserId = userId;
        Token = token;
        TokenFamily = tokenFamily;
        ExpiresAt = expiresAt;
        CreatedByIp = createdByIp;
        UserAgent = userAgent;
        IsRevoked = false;
    }

    public void Revoke(string reason)
    {
        if (IsRevoked) return;

        IsRevoked = true;
        RevokedReason = reason;
        RevokedAt = DateTime.UtcNow;
        MarkAsUpdated();
    }

    // Create a new token in the same family (rotation pattern)
    public RefreshToken CreateRotationToken(
        string newToken,
        DateTime expiresAt,
        string? createdByIp = null,
        string? userAgent = null)
    {
        Revoke("Token rotated");

        return new RefreshToken(
            UserId,
            newToken,
            TokenFamily,
            expiresAt,
            createdByIp,
            userAgent);
    }
}