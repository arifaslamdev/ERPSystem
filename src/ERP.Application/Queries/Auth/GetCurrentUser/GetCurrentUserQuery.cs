using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using MediatR;

namespace ERP.Application.Queries.Auth.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<Result<CurrentUserDto>>;
