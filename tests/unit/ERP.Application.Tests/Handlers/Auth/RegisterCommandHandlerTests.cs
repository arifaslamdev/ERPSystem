using ERP.Application.Commands.Auth.Register;
using ERP.Domain.Entities;
using ERP.Domain.Interfaces;
using ERP.Domain.Services;
using ERP.Application.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Handlers.Auth;

public class RegisterCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithAvailableEmail_ShouldCreateUserAndReturnSuccess()
    {
        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(x => x.ExistsByEmailAsync("test@erp.com", It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var roleRepo = new Mock<IRoleRepository>();
        roleRepo.Setup(x => x.GetByNameAsync("Employee", It.IsAny<CancellationToken>())).ReturnsAsync(Role.Employee());

        var refreshRepo = new Mock<IRefreshTokenRepository>();
        var jwt = new Mock<IJwtTokenService>();
        jwt.Setup(x => x.GenerateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), null)).Returns("access");
        jwt.Setup(x => x.GenerateRefreshToken(It.IsAny<string>())).Returns("refresh");

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(x => x.HashPassword("Pass123!")).Returns("hash");

        var uow = new Mock<IUnitOfWork>();

        var sut = new RegisterCommandHandler(userRepo.Object, roleRepo.Object, refreshRepo.Object, jwt.Object, hasher.Object, uow.Object);

        var result = await sut.Handle(new RegisterCommand("test@erp.com", "Pass123!", "First", "Last"), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Roles.Should().Contain("Employee");
        userRepo.Verify(x => x.AddAsync(It.IsAny<AppUser>(), It.IsAny<CancellationToken>()), Times.Once);
        refreshRepo.Verify(x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
