using FluentAssertions;
using ERP.Application.DTOs.HR;
using ERP.Application.Validators.HR;
using Xunit;

namespace ERP.Application.Tests.Validators;

/// <summary>
/// Unit tests for CreateEmployeeRequestValidator.
/// Validates employee code, name, email, hire date, department, and salary rules.
/// </summary>
public class CreateEmployeeRequestValidatorTests
{
    private readonly CreateEmployeeRequestValidator _validator;

    public CreateEmployeeRequestValidatorTests()
    {
        _validator = new CreateEmployeeRequestValidator();
    }

    /// <summary>
    /// Helper to create a valid employee request for modification in tests.
    /// </summary>
    private static CreateEmployeeRequest CreateValidRequest() => new()
    {
        EmployeeCode = "EMP-001",
        FirstName = "Alice",
        LastName = "Johnson",
        Email = "alice.johnson@erp-demo.com",
        Phone = "+1-555-0101",
        HireDate = DateTime.UtcNow,
        DepartmentId = Guid.Parse("D0000000-0000-0000-0000-000000000001"),
        Position = "Software Engineer",
        BaseSalary = 95000.00m,
        Address = new AddressDto
        {
            Street = "123 Main St",
            City = "Springfield",
            State = "IL",
            Country = "US",
            ZipCode = "62701"
        }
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
    // Employee Code Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyEmployeeCode_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { EmployeeCode = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "EmployeeCode" &&
            e.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithNullEmployeeCode_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { EmployeeCode = null! };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EmployeeCode");
    }

    // ========================================================================
    // First Name Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyFirstName_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { FirstName = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    [Fact]
    public void Validate_WithWhitespaceOnlyFirstName_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { FirstName = "   " };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    // ========================================================================
    // Last Name Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyLastName_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { LastName = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "LastName");
    }

    // ========================================================================
    // Email Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyEmail_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { Email = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("@missing-local.com")]
    [InlineData("missing-domain@")]
    public void Validate_WithInvalidEmailFormat_ShouldHaveValidationError(string email)
    {
        // Arrange
        var request = CreateValidRequest() with { Email = email };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Email" &&
            e.ErrorMessage.Contains("valid", StringComparison.OrdinalIgnoreCase));
    }

    // ========================================================================
    // Hire Date Validation
    // ========================================================================

    [Fact]
    public void Validate_WithFutureHireDate_ShouldHaveValidationError()
    {
        // Arrange - hire dates should not be in the future
        var request = CreateValidRequest() with
        {
            HireDate = DateTime.UtcNow.AddDays(60)
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "HireDate");
    }

    // ========================================================================
    // Base Salary Validation
    // ========================================================================

    [Fact]
    public void Validate_WithNegativeBaseSalary_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { BaseSalary = -5000.00m };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "BaseSalary");
    }

    [Fact]
    public void Validate_WithZeroBaseSalary_ShouldHaveValidationError()
    {
        // Arrange - base salary must be greater than zero
        var request = CreateValidRequest() with { BaseSalary = 0m };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "BaseSalary");
    }

    [Fact]
    public void Validate_WithPositiveBaseSalary_ShouldBeValid()
    {
        // Arrange
        var request = CreateValidRequest() with { BaseSalary = 125000.50m };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // ========================================================================
    // Phone Validation (optional field)
    // ========================================================================

    [Fact]
    public void Validate_WithNullPhone_ShouldBeValid()
    {
        // Arrange - phone is optional
        var request = CreateValidRequest() with { Phone = null };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // ========================================================================
    // Multiple Validation Errors
    // ========================================================================

    [Fact]
    public void Validate_WithMultipleInvalidFields_ShouldReportAllErrors()
    {
        // Arrange - multiple required fields missing
        var request = new CreateEmployeeRequest
        {
            EmployeeCode = string.Empty,
            FirstName = string.Empty,
            LastName = string.Empty,
            Email = string.Empty,
            HireDate = DateTime.UtcNow.AddDays(365),
            Position = string.Empty,
            BaseSalary = -100m
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterOrEqualTo(5);
    }
}
