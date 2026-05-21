using FluentAssertions;
using ERP.Application.DTOs.Inventory;
using ERP.Application.Validators.Inventory;
using ERP.Domain.Enums;
using Xunit;

namespace ERP.Application.Tests.Validators;

/// <summary>
/// Unit tests for CreateProductRequestValidator.
/// Validates product code, name, pricing, and reorder level rules.
/// </summary>
public class CreateProductRequestValidatorTests
{
    private readonly CreateProductRequestValidator _validator;

    public CreateProductRequestValidatorTests()
    {
        _validator = new CreateProductRequestValidator();
    }

    /// <summary>
    /// Helper to create a valid request for modification in individual tests.
    /// </summary>
    private static CreateProductRequest CreateValidRequest() => new()
    {
        ProductCode = "PRD-001",
        Name = "Laptop",
        Category = ProductCategory.Electronics,
        UnitOfMeasure = "Each",
        UnitPrice = 1299.99m,
        ReorderLevel = 10
    };

    // ========================================================================
    // Valid Requests
    // ========================================================================

    [Fact]
    public void Validate_WithValidRequest_ShouldHaveNoErrors()
    {
        // Arrange
        var request = CreateValidRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // ========================================================================
    // Product Code Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyProductCode_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { ProductCode = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "ProductCode" &&
            e.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithNullProductCode_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { ProductCode = null! };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ProductCode");
    }

    [Fact]
    public void Validate_WithWhitespaceOnlyProductCode_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { ProductCode = "   " };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ProductCode");
    }

    // ========================================================================
    // Product Name Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyName_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { Name = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Name" &&
            e.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithNullName_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { Name = null! };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    // ========================================================================
    // Unit Price Validation
    // ========================================================================

    [Fact]
    public void Validate_WithZeroUnitPrice_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { UnitPrice = 0m };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "UnitPrice" &&
            e.ErrorMessage.Contains("greater than", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithNegativeUnitPrice_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { UnitPrice = -10.00m };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "UnitPrice");
    }

    // ========================================================================
    // Reorder Level Validation
    // ========================================================================

    [Fact]
    public void Validate_WithNegativeReorderLevel_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { ReorderLevel = -1 };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "ReorderLevel" &&
            e.ErrorMessage.Contains("greater than or equal", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithZeroReorderLevel_ShouldBeValid()
    {
        // Arrange - zero reorder level is valid (item not tracked for reorder)
        var request = CreateValidRequest() with { ReorderLevel = 0 };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // ========================================================================
    // Category Validation
    // ========================================================================

    [Fact]
    public void Validate_WithDefaultCategory_ShouldStillBeValid()
    {
        // Arrange - Category is an enum, default value (0 = Electronics) is valid
        var request = CreateValidRequest() with { Category = ProductCategory.Electronics };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // ========================================================================
    // Unit of Measure Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyUnitOfMeasure_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { UnitOfMeasure = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "UnitOfMeasure");
    }
}
