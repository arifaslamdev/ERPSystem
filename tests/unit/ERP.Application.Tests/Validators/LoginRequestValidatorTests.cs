using FluentAssertions;
using ERP.Application.DTOs.Auth;
using ERP.Application.Validators.Auth;
using Xunit;

namespace ERP.Application.Tests.Validators;

/// <summary>
/// Unit tests for LoginRequestValidator.
/// Validates email format and password presence.
/// </summary>
public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _validator;

    public LoginRequestValidatorTests()
    {
        _validator = new LoginRequestValidator();
    }

    // ========================================================================
    // Valid Requests
    // ========================================================================

    [Fact]
    public void Validate_WithValidRequest_ShouldHaveNoErrors()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "admin@erp-demo.com",
            Password = "P@ssw0rd"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // ========================================================================
    // Email Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyEmail_ShouldHaveValidationError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = string.Empty,
            Password = "P@ssw0rd"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Email" &&
            e.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithNullEmail_ShouldHaveValidationError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = null!,
            Password = "P@ssw0rd"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("missing-at-sign.com")]
    [InlineData("@missing-local.com")]
    [InlineData("missing-domain@")]
    [InlineData("spaces in@email.com")]
    public void Validate_WithInvalidEmailFormat_ShouldHaveValidationError(string email)
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = email,
            Password = "P@ssw0rd"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Email" &&
            e.ErrorMessage.Contains("valid", StringComparison.OrdinalIgnoreCase));
    }

    // ========================================================================
    // Password Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyPassword_ShouldHaveValidationError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "admin@erp-demo.com",
            Password = string.Empty
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Password" &&
            e.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithNullPassword_ShouldHaveValidationError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "admin@erp-demo.com",
            Password = null!
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    // ========================================================================
    // Combined Validation
    // ========================================================================

    [Fact]
    public void Validate_WithBothEmailAndPasswordEmpty_ShouldHaveMultipleErrors()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = string.Empty,
            Password = string.Empty
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterOrEqualTo(2);
    }
}
