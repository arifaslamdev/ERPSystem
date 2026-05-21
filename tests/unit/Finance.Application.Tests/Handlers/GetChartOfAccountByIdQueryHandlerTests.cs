using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Interfaces;
using Finance.Application.Queries.GetChartOfAccountById;
using Finance.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace Finance.Application.Tests.Handlers;

public class GetChartOfAccountByIdQueryHandlerTests
{
    private readonly Mock<IRepository<ChartOfAccount>> _repositoryMock;
    private readonly GetChartOfAccountByIdQueryHandler _handler;

    public GetChartOfAccountByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IRepository<ChartOfAccount>>();
        _handler = new GetChartOfAccountByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidId_ReturnsSuccessWithAccount()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = new ChartOfAccount(
            "ACC001",
            "Cash Account",
            ERP.Domain.Enums.AccountType.Asset,
            null,
            "Test description");

        // Use reflection to set private Id field
        typeof(ChartOfAccount).GetProperty("Id")!.SetValue(account, accountId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var query = new GetChartOfAccountByIdQuery(accountId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(accountId);
        result.Value.AccountCode.Should().Be("ACC001");
        result.Value.AccountName.Should().Be("Cash Account");
    }

    [Fact]
    public async Task Handle_WithNonExistentId_ReturnsFailure()
    {
        // Arrange
        var accountId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChartOfAccount?)null);

        var query = new GetChartOfAccountByIdQuery(accountId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("ChartOfAccount.NotFound");
        result.ErrorDescription.Should().Contain("was not found");
    }
}