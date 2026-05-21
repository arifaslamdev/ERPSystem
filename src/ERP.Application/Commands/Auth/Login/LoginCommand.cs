using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using MediatR;

namespace ERP.Application.Commands.Auth.Login;

public sealed record LoginCommand(string Email, string Password)
    : IRequest<Result<LoginResponse>>;