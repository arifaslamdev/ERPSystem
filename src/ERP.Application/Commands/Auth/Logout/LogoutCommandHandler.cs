using ERP.Application.Common;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Commands.Auth.Logout;

public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result<int>>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var revoked = await _refreshTokenRepository.RevokeAllUserTokensAsync(request.UserId, "User logout", cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(revoked);
    }
}
