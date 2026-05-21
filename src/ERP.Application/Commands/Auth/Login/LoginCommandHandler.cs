using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using ERP.Domain.Services;
using MediatR;

namespace ERP.Application.Commands.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await _userRepository.GetByEmailWithRolesAsync(request.Email, cancellationToken);

        if (user is null)
        {
            return Result<LoginResponse>.Failure(
                "AUTH_INVALID_CREDENTIALS",
                "Invalid email or password.");
        }

        if (!user.IsActive)
        {
            return Result<LoginResponse>.Failure(
                "AUTH_ACCOUNT_DISABLED",
                "Your account has been deactivated. Contact administrator.");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result<LoginResponse>.Failure(
                "AUTH_INVALID_CREDENTIALS",
                "Invalid email or password.");
        }

        // Generate tokens
        var roles = user.Roles
            .Where(ur => ur.Role is not null)
            .Select(ur => ur.Role!.Name)
            .ToList();
        var expiration = DateTime.UtcNow.AddMinutes(60);
        var accessToken = _jwtTokenService.GenerateToken(
            user.Id.ToString(),
            user.Email,
            roles);

        // Generate refresh token with rotation
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken(user.Id.ToString());
        var tokenFamily = Guid.NewGuid().ToString();
        var refreshToken = new Domain.Entities.RefreshToken(
            userId: user.Id,
            token: refreshTokenValue,
            tokenFamily: tokenFamily,
            expiresAt: DateTime.UtcNow.AddDays(7),
            createdByIp: null,
            userAgent: null);

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        // Record login and save
        user.RecordLogin();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new LoginResponse
        {
            Token = accessToken,
            RefreshToken = refreshTokenValue,
            Expiration = expiration,
            UserName = user.Email,
            Roles = roles
        };

        return Result<LoginResponse>.Success(response);
    }
}
