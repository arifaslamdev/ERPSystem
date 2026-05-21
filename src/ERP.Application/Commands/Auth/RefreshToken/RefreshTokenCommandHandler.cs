using System.Security.Claims;
using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using ERP.Application.Interfaces;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Commands.Auth.RefreshToken;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<LoginResponse>>
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenCommandHandler(
        IJwtTokenService jwtTokenService,
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _jwtTokenService = jwtTokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LoginResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var principal = _jwtTokenService.ValidateToken(request.AccessToken);
        if (principal is null)
        {
            return Result<LoginResponse>.Failure("AUTH_INVALID_ACCESS_TOKEN", "Invalid or expired access token.");
        }

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? principal.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Result<LoginResponse>.Failure("AUTH_MALFORMED_TOKEN", "Malformed token.");
        }

        var refreshToken = await _refreshTokenRepository.GetByTokenWithUserAsync(request.RefreshToken, cancellationToken);
        if (refreshToken is null)
        {
            return Result<LoginResponse>.Failure("AUTH_REFRESH_NOT_FOUND", "Refresh token not recognized.");
        }

        if (refreshToken.UserId != userId)
        {
            return Result<LoginResponse>.Failure("AUTH_TOKEN_MISMATCH", "Token mismatch.");
        }

        if (!refreshToken.IsActive)
        {
            if (refreshToken.IsRevoked || refreshToken.IsExpired)
            {
                await _refreshTokenRepository.RevokeTokenFamilyAsync(refreshToken.TokenFamily, "Token reuse detected - family revoked", cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return Result<LoginResponse>.Failure("AUTH_SESSION_EXPIRED", "Session expired. Please log in again.");
        }

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return Result<LoginResponse>.Failure("AUTH_ACCOUNT_INACTIVE", "Account not found or inactive.");
        }

        var roles = user.Roles
            .Where(ur => ur.Role is not null)
            .Select(ur => ur.Role!.Name)
            .ToList();
        var newAccessToken = _jwtTokenService.GenerateToken(user.Id.ToString(), user.Email, roles);
        var newRefreshTokenValue = _jwtTokenService.GenerateRefreshToken(user.Id.ToString());

        var newRefreshToken = refreshToken.CreateRotationToken(
            newRefreshTokenValue,
            DateTime.UtcNow.AddDays(7));

        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<LoginResponse>.Success(new LoginResponse
        {
            Token = newAccessToken,
            RefreshToken = newRefreshTokenValue,
            Expiration = DateTime.UtcNow.AddMinutes(60),
            UserName = user.FullName,
            Roles = roles
        });
    }
}
