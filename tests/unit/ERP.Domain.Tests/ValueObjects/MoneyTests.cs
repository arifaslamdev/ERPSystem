using FluentAssertions;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Domain.Tests.ValueObjects;

public class MoneyTests
{
    // ========================================================================
    // Creation
    // ========================================================================

    [Fact]
    public void Create_WithValidAmountAndCurrency_ShouldSucceed()
    {
        // Arrange & Act
        var money = new Money(100.50m, "USD");

        // Assert
        money.Amount.Should().Be(100.50m);
        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Create_WithDefaultCurrency_ShouldUseUSD()
    {
        // Arrange & Act
        var money = new Money(50.00m);

        // Assert
        money.Amount.Should().Be(50.00m);
        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Create_WithZeroAmount_ShouldSucceed()
    {
        // Arrange & Act
        var money = new Money(0m, "EUR");

        // Assert
        money.Amount.Should().Be(0m);
        money.Currency.Should().Be("EUR");
    }

    // ========================================================================
    // Validation - Negative Amount
    // ========================================================================

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var act = () => new Money(-10.00m, "USD");

        // Assert
        act.Should().Throw<BusinessRuleViolationException>()
           .WithMessage("*negative*");
    }

    [Fact]
    public void Create_WithNegativeAmountAndCustomMessage_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var act = () => new Money(-0.01m, "GBP");

        // Assert
        act.Should().Throw<BusinessRuleViolationException>();
    }

    // ========================================================================
    // Validation - Invalid Currency
    // ========================================================================

    [Theory]
    [InlineData(null!)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidCurrency_ShouldThrowArgumentException(string currency)
    {
        // Arrange
        var act = () => new Money(100m, currency);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithLowercaseCurrency_ShouldNormalizeToUppercase()
    {
        // Arrange & Act
        var money = new Money(100m, "usd");

        // Assert
        money.Currency.Should().Be("USD");
    }

    // ========================================================================
    // Arithmetic Operations - Addition
    // ========================================================================

    [Fact]
    public void Add_TwoSameCurrencyAmounts_ShouldReturnSum()
    {
        // Arrange
        var a = new Money(100.00m, "USD");
        var b = new Money(50.25m, "USD");

        // Act
        var result = a + b;

        // Assert
        result.Amount.Should().Be(150.25m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Add_UsingOperator_ShouldReturnSum()
    {
        // Arrange
        var a = new Money(200m, "EUR");
        var b = new Money(300m, "EUR");

        // Act
        var result = a + b;

        // Assert
        result.Amount.Should().Be(500m);
    }

    // ========================================================================
    // Arithmetic Operations - Subtraction
    // ========================================================================

    [Fact]
    public void Subtract_TwoSameCurrencyAmounts_ShouldReturnDifference()
    {
        // Arrange
        var a = new Money(100.00m, "USD");
        var b = new Money(30.00m, "USD");

        // Act
        var result = a - b;

        // Assert
        result.Amount.Should().Be(70.00m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Subtract_ResultingInNegative_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var a = new Money(10.00m, "USD");
        var b = new Money(50.00m, "USD");

        // Act
        var act = () => a - b;

        // Assert
        act.Should().Throw<BusinessRuleViolationException>()
           .WithMessage("*negative*");
    }

    // ========================================================================
    // Arithmetic Operations - Scalar Multiplication
    // ========================================================================

    [Fact]
    public void Multiply_ByPositiveScalar_ShouldReturnScaledAmount()
    {
        // Arrange
        var money = new Money(100.00m, "USD");

        // Act
        var result = money * 3;

        // Assert
        result.Amount.Should().Be(300.00m);
        result.Currency.Should().Be("USD");
    }

    [Fact]
    public void Multiply_ByZero_ShouldReturnZeroMoney()
    {
        // Arrange
        var money = new Money(100.00m, "USD");

        // Act
        var result = money * 0;

        // Assert
        result.Amount.Should().Be(0m);
    }

    [Fact]
    public void Multiply_ByNegativeScalar_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var money = new Money(100.00m, "USD");

        // Act
        var act = () => money * -2;

        // Assert
        act.Should().Throw<BusinessRuleViolationException>();
    }

    // ========================================================================
    // Currency Mismatch
    // ========================================================================

    [Fact]
    public void Add_DifferentCurrencies_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var usd = new Money(100m, "USD");
        var eur = new Money(50m, "EUR");

        // Act
        var act = () => usd + eur;

        // Assert
        act.Should().Throw<BusinessRuleViolationException>()
           .WithMessage("*currency*");
    }

    [Fact]
    public void Subtract_DifferentCurrencies_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var usd = new Money(100m, "USD");
        var gbp = new Money(50m, "GBP");

        // Act
        var act = () => usd - gbp;

        // Assert
        act.Should().Throw<BusinessRuleViolationException>()
           .WithMessage("*currency*");
    }

    // ========================================================================
    // Equality
    // ========================================================================

    [Fact]
    public void Equals_SameAmountAndCurrency_ShouldBeEqual()
    {
        // Arrange
        var a = new Money(100.00m, "USD");
        var b = new Money(100.00m, "USD");

        // Assert
        a.Should().Be(b);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentAmount_ShouldNotBeEqual()
    {
        // Arrange
        var a = new Money(100.00m, "USD");
        var b = new Money(200.00m, "USD");

        // Assert
        a.Should().NotBe(b);
    }

    [Fact]
    public void Equals_DifferentCurrency_ShouldNotBeEqual()
    {
        // Arrange
        var a = new Money(100.00m, "USD");
        var b = new Money(100.00m, "EUR");

        // Assert
        a.Should().NotBe(b);
    }

    [Fact]
    public void Equals_Null_ShouldNotBeEqual()
    {
        // Arrange
        var money = new Money(100.00m, "USD");

        // Assert
        money.Equals(null).Should().BeFalse();
    }

    // ========================================================================
    // Static Factory Methods
    // ========================================================================

    [Fact]
    public void Zero_WithCurrency_ShouldReturnZeroMoney()
    {
        // Act
        var zero = Money.Zero("USD");

        // Assert
        zero.Amount.Should().Be(0m);
        zero.Currency.Should().Be("USD");
    }

    // ========================================================================
    // ToString
    // ========================================================================

    [Fact]
    public void ToString_ShouldReturnFormattedAmountWithCurrency()
    {
        // Arrange
        var money = new Money(1234.56m, "USD");

        // Act
        var str = money.ToString();

        // Assert
        str.Should().Contain("1234.56");
        str.Should().Contain("USD");
    }
}
