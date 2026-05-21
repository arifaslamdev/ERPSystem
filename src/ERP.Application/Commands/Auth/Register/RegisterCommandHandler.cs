using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using ERP.Domain.Services;
using MediatR;

namespace ERP.Application.Commands.Auth.Register;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LoginResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            return Result<LoginResponse>.Failure("AUTH_EMAIL_TAKEN", "Email already taken.");
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);
        var user = new AppUser(request.Email, passwordHash, request.FirstName, request.LastName);

        var defaultRole = await _roleRepository.GetByNameAsync("Employee", cancellationToken);
        if (defaultRole is not null)
        {
            user.AddRole(defaultRole);
        }

        await _userRepository.AddAsync(user, cancellationToken);

        var roles = defaultRole is null ? new List<string>() : new List<string> { defaultRole.Name };
        var accessToken = _jwtTokenService.GenerateToken(user.Id.ToString(), user.Email, roles);
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken(user.Id.ToString());

        var refreshToken = new ERP.Domain.Entities.RefreshToken(
            userId: user.Id,
            token: refreshTokenValue,
            tokenFamily: Guid.NewGuid().ToString(),
            expiresAt: DateTime.UtcNow.AddDays(7));

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<LoginResponse>.Success(new LoginResponse
        {
            Token = accessToken,
            RefreshToken = refreshTokenValue,
            Expiration = DateTime.UtcNow.AddMinutes(60),
            UserName = user.FullName,
            Roles = roles
        });
    }
}
