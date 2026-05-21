using ERP.Domain.Enums;
using ERP.Domain.ValueObjects;
using ERP.Domain.Exceptions;
using Finance.Domain.Entities;
using Xunit;
using FluentAssertions;

namespace ERP.Domain.Tests.Entities;

public class ChartOfAccountTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var account = new ChartOfAccount(
            "1000",
            "Cash Account",
            AccountType.Asset,
            null,
            "Test description");

        account.AccountCode.Should().Be("1000");
        account.AccountName.Should().Be("Cash Account");
        account.AccountType.Should().Be(AccountType.Asset);
        account.IsActive.Should().BeTrue();
        account.Balance.Should().Be(Money.Zero("USD"));
    }

    [Fact]
    public void Create_WithEmptyCode_ShouldThrowArgumentException()
    {
        var action = () => new ChartOfAccount(
            "",
            "Cash Account",
            AccountType.Asset);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*accountCode*");
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        var action = () => new ChartOfAccount(
            "1000",
            "",
            AccountType.Asset);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*accountName*");
    }

    [Fact]
    public void Create_WithInvalidAccountType_ShouldThrowBusinessRuleViolation()
    {
        var action = () => new ChartOfAccount(
            "1000",
            "Test Account",
            (AccountType)99);

        action.Should().Throw<BusinessRuleViolationException>()
            .WithMessage("*not a valid account type*");
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        var account = new ChartOfAccount(
            "1000",
            "Cash Account",
            AccountType.Asset);

        account.Deactivate();
        account.IsActive.Should().BeFalse();

        account.Activate();
        account.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        var account = new ChartOfAccount(
            "1000",
            "Cash Account",
            AccountType.Asset);

        account.IsActive.Should().BeTrue();

        account.Deactivate();
        account.IsActive.Should().BeFalse();
    }

    [Fact]
    public void UpdateDetails_ShouldUpdateProperties()
    {
        var account = new ChartOfAccount(
            "1000",
            "Cash Account",
            AccountType.Asset);

        account.UpdateDetails(
            "Bank Account",
            AccountType.Asset,
            null,
            "Updated description");

        account.AccountName.Should().Be("Bank Account");
        account.Description.Should().Be("Updated description");
    }

    [Fact]
    public void UpdateDetails_WithEmptyName_ShouldThrowArgumentException()
    {
        var account = new ChartOfAccount(
            "1000",
            "Cash Account",
            AccountType.Asset);

        var action = () => account.UpdateDetails(
            "",
            AccountType.Asset,
            null,
            null);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*accountName*");
    }

    [Fact]
    public void UpdateBalance_WithValidDebit_ShouldIncreaseAssetBalance()
    {
        var account = new ChartOfAccount(
            "1000",
            "Cash Account",
            AccountType.Asset,
            currency: "USD");

        account.UpdateBalance(100m, TransactionType.Debit);

        account.Balance.Amount.Should().Be(100m);
    }

    [Fact]
    public void UpdateBalance_NegativeAmount_ShouldThrow()
    {
        var account = new ChartOfAccount(
            "1000",
            "Cash Account",
            AccountType.Asset);

        var action = () => account.UpdateBalance(-50m, TransactionType.Debit);

        action.Should().Throw<BusinessRuleViolationException>()
            .WithMessage("*non-negative*");
    }
}