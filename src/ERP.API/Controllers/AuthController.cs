using ERP.Application.Commands.Auth.ChangePassword;
using ERP.Application.Commands.Auth.Login;
using ERP.Application.Commands.Auth.Logout;
using ERP.Application.Commands.Auth.RefreshToken;
using ERP.Application.Commands.Auth.Register;
using ERP.Application.Common;
using ERP.Application.DTOs.Auth;
using ERP.Application.Queries.Auth.GetCurrentUser;
using ERP.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[EnableRateLimiting("AuthLimiter")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;

    public AuthController(IMediator mediator, ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        if (result.IsFailure)
        {
            return Unauthorized(ApiResponse<LoginResponse>.Fail(result.ErrorDescription!, [result.ErrorCode!], StatusCodes.Status401Unauthorized));
        }

        return Ok(ApiResponse<LoginResponse>.Success(result.Value!, "Login successful."));
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new RegisterCommand(request.Email, request.Password, request.FirstName, request.LastName),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<LoginResponse>.Fail(result.ErrorDescription!, [result.ErrorCode!], StatusCodes.Status400BadRequest));
        }

        return Ok(ApiResponse<LoginResponse>.Success(result.Value!, "Registration successful."));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RefreshTokenCommand(request.Token, request.RefreshToken), cancellationToken);
        if (result.IsFailure)
        {
            return Unauthorized(ApiResponse<LoginResponse>.Fail(result.ErrorDescription!, [result.ErrorCode!], StatusCodes.Status401Unauthorized));
        }

        return Ok(ApiResponse<LoginResponse>.Success(result.Value!, "Token refreshed successfully."));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Logout(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new LogoutCommand(userId), cancellationToken);
        return Ok(ApiResponse<object>.Success(new { TokensRevoked = result.Value }, "Logout successful."));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Me(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new GetCurrentUserQuery(userId), cancellationToken);
        if (result.IsFailure)
        {
            return Unauthorized();
        }

        return Ok(ApiResponse<object>.Success(result.Value!, "Current user information retrieved."));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new ChangePasswordCommand(userId, request.CurrentPassword, request.NewPassword), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<object>.Fail(result.ErrorDescription!, [result.ErrorCode!], StatusCodes.Status400BadRequest));
        }

        return Ok(ApiResponse<object>.Success(new { TokensRevoked = true }, "Password changed successfully. Please log in again."));
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        userId = Guid.Empty;
        var userIdText = _currentUserService.UserId;
        return !string.IsNullOrWhiteSpace(userIdText) && Guid.TryParse(userIdText, out userId);
    }
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
