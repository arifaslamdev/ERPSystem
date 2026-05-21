using ERP.Application.Commands.Auth.RefreshToken;
using ERP.Application.Interfaces;
using ERP.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Handlers.Auth;

public class RefreshTokenCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithInvalidAccessToken_ShouldReturnFailure()
    {
        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(x => x.ValidateToken("bad")).Returns((System.Security.Claims.ClaimsPrincipal?)null);

        var refreshRepo = new Mock<IRefreshTokenRepository>();
        var userRepo = new Mock<IUserRepository>();
        var uow = new Mock<IUnitOfWork>();

        var sut = new RefreshTokenCommandHandler(jwt.Object, refreshRepo.Object, userRepo.Object, uow.Object);

        var result = await sut.Handle(new RefreshTokenCommand("bad", "refresh"), default);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_INVALID_ACCESS_TOKEN");
    }
}
