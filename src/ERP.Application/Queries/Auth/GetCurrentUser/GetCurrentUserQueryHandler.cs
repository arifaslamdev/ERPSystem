using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using ERP.Domain.Interfaces;
using MediatR;

namespace ERP.Application.Queries.Auth.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<CurrentUserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetCurrentUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<CurrentUserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result<CurrentUserDto>.Failure("AUTH_USER_NOT_FOUND", "User not found.");
        }

        return Result<CurrentUserDto>.Success(new CurrentUserDto
        {
            UserId = user.Id,
            UserName = user.FullName,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = user.Roles
                .Where(r => r.Role is not null)
                .Select(r => r.Role!.Name)
                .ToList(),
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt,
            CreatedAt = user.CreatedAt
        });
    }
}
