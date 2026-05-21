using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using MediatR;

namespace ERP.Application.Commands.Auth.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName) : IRequest<Result<LoginResponse>>;
