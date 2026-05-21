using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using MediatR;

namespace ERP.Application.Commands.Auth.RefreshToken;

public sealed record RefreshTokenCommand(string AccessToken, string RefreshToken)
    : IRequest<Result<LoginResponse>>;