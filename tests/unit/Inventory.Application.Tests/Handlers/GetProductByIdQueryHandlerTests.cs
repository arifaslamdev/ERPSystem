using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Enums;
using ERP.Domain.ValueObjects;
using ERP.Domain.Interfaces;
using Inventory.Application.Queries.GetProductById;
using Inventory.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace Inventory.Application.Tests.Handlers;

public class GetProductByIdQueryHandlerTests
{
    private readonly Mock<IRepository<Product>> _repositoryMock;
    private readonly GetProductByIdQueryHandler _handler;

    public GetProductByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IRepository<Product>>();
        _handler = new GetProductByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidId_ReturnsSuccessWithProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product(
            "PROD001",
            "Test Product",
            "Test description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"),
            10);

        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var query = new GetProductByIdQuery(productId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(productId);
        result.Value.ProductCode.Should().Be("PROD001");
        result.Value.Name.Should().Be("Test Product");
        result.Value.UnitPrice.Should().Be(99.99m);
        result.Value.NeedsReorder.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WithNonExistentId_ReturnsFailure()
    {
        // Arrange
        var productId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var query = new GetProductByIdQuery(productId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("Product.NotFound");
    }

    [Fact]
    public async Task Handle_WithStockBelowReorderLevel_ReturnsNeedsReorderTrue()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product(
            "PROD002",
            "Low Stock Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(50m, "USD"),
            100); // High reorder level

        // Force stock to be below reorder level by using reflection
        // Note: In real scenario, the product would be created with proper stock

        typeof(Product).GetProperty("Id")!.SetValue(product, productId);

        // Use UpdateStock to set stock to 5 (below reorder level of 100)
        product.UpdateStock(5, StockMovementType.Adjustment);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var query = new GetProductByIdQuery(productId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.NeedsReorder.Should().BeTrue();
    }
}