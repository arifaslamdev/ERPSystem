using ERP.Application.Commands.Auth.ChangePassword;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using ERP.Domain.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Handlers.Auth;

public class ChangePasswordCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithWrongCurrentPassword_ShouldReturnFailure()
    {
        var userId = Guid.NewGuid();
        var user = new AppUser("user@test.com", "hashed", "A", "User");

        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var refreshRepo = new Mock<IRefreshTokenRepository>();
        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(x => x.VerifyPassword("wrong", "hashed")).Returns(false);

        var uow = new Mock<IUnitOfWork>();
        var sut = new ChangePasswordCommandHandler(userRepo.Object, refreshRepo.Object, hasher.Object, uow.Object);

        var result = await sut.Handle(new ChangePasswordCommand(userId, "wrong", "newPass"), default);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_CURRENT_PASSWORD_INVALID");
        refreshRepo.Verify(x => x.RevokeAllUserTokensAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
