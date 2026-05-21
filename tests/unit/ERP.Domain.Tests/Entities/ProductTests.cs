using ERP.Domain.Enums;
using ERP.Domain.ValueObjects;
using ERP.Domain.Exceptions;
using Inventory.Domain.Entities;
using Xunit;
using FluentAssertions;

namespace ERP.Domain.Tests.Entities;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Test description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"),
            10);

        product.ProductCode.Should().Be("PROD001");
        product.Name.Should().Be("Test Product");
        product.Category.Should().Be(ProductCategory.Electronics);
        product.UnitOfMeasure.Should().Be("EA");
        product.UnitPrice.Amount.Should().Be(99.99m);
        product.ReorderLevel.Should().Be(10);
        product.IsActive.Should().BeTrue();
        product.CurrentStock.Should().Be(0);
    }

    [Fact]
    public void Create_WithEmptyCode_ShouldThrowArgumentException()
    {
        var action = () => new Product(
            "",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        action.Should().Throw<ArgumentException>()
            .WithMessage("*product code*");
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldThrowBusinessRuleViolation()
    {
        var action = () => new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(-10m, "USD"));

        action.Should().Throw<BusinessRuleViolationException>()
            .WithMessage("*Amount cannot be negative*");
    }

    [Fact]
    public void UpdateStock_WithInMovement_ShouldIncreaseStock()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.UpdateStock(50, StockMovementType.In);

        product.CurrentStock.Should().Be(50);
    }

    [Fact]
    public void UpdateStock_WithOutMovement_ShouldDecreaseStock()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.UpdateStock(50, StockMovementType.In);
        product.UpdateStock(20, StockMovementType.Out);

        product.CurrentStock.Should().Be(30);
    }

    [Fact]
    public void UpdateStock_OutMoreThanAvailable_ShouldThrow()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.UpdateStock(10, StockMovementType.In);

        var action = () => product.UpdateStock(20, StockMovementType.Out);

        action.Should().Throw<BusinessRuleViolationException>()
            .WithMessage("*Insufficient stock for product*");
    }

    [Fact]
    public void UpdateStock_NegativeQuantity_ShouldThrow()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        var action = () => product.UpdateStock(-10, StockMovementType.In);

        action.Should().Throw<BusinessRuleViolationException>()
            .WithMessage("*Quantity must be greater than zero*");
    }

    [Fact]
    public void UpdateStock_WithAdjustment_ShouldSetDirectly()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.UpdateStock(100, StockMovementType.Adjustment);

        product.CurrentStock.Should().Be(100);
    }

    [Fact]
    public void NeedsReorder_WhenStockBelowReorderLevel_ShouldReturnTrue()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"),
            20);

        product.UpdateStock(10, StockMovementType.Adjustment);

        product.NeedsReorder.Should().BeTrue();
    }

    [Fact]
    public void NeedsReorder_WhenStockAboveReorderLevel_ShouldReturnFalse()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"),
            10);

        product.UpdateStock(50, StockMovementType.Adjustment);

        product.NeedsReorder.Should().BeFalse();
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.IsActive.Should().BeTrue();

        product.Deactivate();

        product.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Deactivate_AlreadyInactive_ShouldThrow()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.Deactivate();

        var action = () => product.Deactivate();

        action.Should().Throw<BusinessRuleViolationException>()
            .WithMessage("*already inactive*");
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.Deactivate();
        product.Activate();

        product.IsActive.Should().BeTrue();
    }

    [Fact]
    public void UpdatePrice_WithValidPrice_ShouldSucceed()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        product.UpdatePrice(new Money(149.99m, "USD"));

        product.UnitPrice.Amount.Should().Be(149.99m);
    }

    [Fact]
    public void UpdatePrice_WithNegativePrice_ShouldThrow()
    {
        var product = new Product(
            "PROD001",
            "Test Product",
            "Description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"));

        var action = () => product.UpdatePrice(new Money(-10m, "USD"));

        action.Should().Throw<BusinessRuleViolationException>()
            .WithMessage("*Amount cannot be negative*");
    }

    [Fact]
    public void UpdateDetails_ShouldUpdateAllProperties()
    {
        var product = new Product(
            "PROD001",
            "Old Name",
            "Old description",
            ProductCategory.Electronics,
            "EA",
            new Money(99.99m, "USD"),
            10);

        product.UpdateDetails(
            "New Name",
            "New description",
            ProductCategory.Furniture,
            "BOX",
            new Money(199.99m, "USD"),
            50,
            false);

        product.Name.Should().Be("New Name");
        product.Description.Should().Be("New description");
        product.Category.Should().Be(ProductCategory.Furniture);
        product.UnitOfMeasure.Should().Be("BOX");
        product.UnitPrice.Amount.Should().Be(199.99m);
        product.ReorderLevel.Should().Be(50);
        product.IsActive.Should().BeFalse();
    }
}