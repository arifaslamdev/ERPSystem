using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using MediatR;

namespace ERP.Application.Commands.Auth.Logout;

public sealed record LogoutCommand(Guid UserId) : IRequest<Result<int>>;
