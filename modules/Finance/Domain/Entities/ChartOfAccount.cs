using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;

namespace Finance.Domain.Entities;

// COA entry for double-entry bookkeeping
public class ChartOfAccount : BaseEntity, IAggregateRoot
{
    private readonly List<ChartOfAccount> _children = [];

    public string AccountCode { get; private set; }
    public string AccountName { get; private set; }
    public AccountType AccountType { get; private set; }
    public Guid? ParentAccountId { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public Money Balance { get; private set; }
    public ChartOfAccount? ParentAccount { get; private set; }
    public IReadOnlyList<ChartOfAccount> Children => _children.AsReadOnly();

    public ChartOfAccount(
        string accountCode,
        string accountName,
        AccountType accountType,
        Guid? parentAccountId = null,
        string? description = null,
        string currency = "USD")
        : base()
    {
        if (string.IsNullOrWhiteSpace(accountCode))
            throw new ArgumentException("Account code cannot be null or empty.", nameof(accountCode));

        if (string.IsNullOrWhiteSpace(accountName))
            throw new ArgumentException("Account name cannot be null or empty.", nameof(accountName));

        if (!Enum.IsDefined(accountType))
            throw new BusinessRuleViolationException(
                "ChartOfAccount.InvalidAccountType",
                $"Account type '{accountType}' is not a valid account type.");

        AccountCode = accountCode.Trim();
        AccountName = accountName.Trim();
        AccountType = accountType;
        ParentAccountId = parentAccountId;
        Description = description?.Trim();
        IsActive = true;
        Balance = Money.Zero(currency);
    }

    private ChartOfAccount() : base()
    {
        AccountCode = string.Empty;
        AccountName = string.Empty;
        AccountType = default;
        Balance = Money.Zero("USD");
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    public void UpdateDetails(
        string accountName,
        AccountType accountType,
        Guid? parentAccountId,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(accountName))
            throw new ArgumentException("Account name cannot be null or empty.", nameof(accountName));

        if (!Enum.IsDefined(accountType))
            throw new BusinessRuleViolationException(
                "ChartOfAccount.InvalidAccountType",
                $"Account type '{accountType}' is not a valid account type.");

        if (parentAccountId.HasValue && parentAccountId.Value == Id)
            throw new BusinessRuleViolationException(
                "ChartOfAccount.SelfReferencingParent",
                "An account cannot be its own parent.");

        AccountName = accountName.Trim();
        AccountType = accountType;
        ParentAccountId = parentAccountId;
        Description = description?.Trim();
        MarkAsUpdated();
    }

    public void UpdateBalance(decimal amount, TransactionType transactionType)
    {
        if (amount < 0)
            throw new BusinessRuleViolationException(
                "ChartOfAccount.NegativeAmount",
                "Transaction amount must be non-negative.");

        var currency = Balance.Currency;
        var delta = new Money(amount, currency);
        var newBalance = transactionType switch
        {
            TransactionType.Debit => AccountType is AccountType.Asset or AccountType.Expense
                ? Balance + delta
                : Balance - delta,
            TransactionType.Credit => AccountType is AccountType.Asset or AccountType.Expense
                ? Balance - delta
                : Balance + delta,
            _ => throw new BusinessRuleViolationException(
                "ChartOfAccount.InvalidTransactionType",
                $"Transaction type '{transactionType}' is not valid.")
        };

        Balance = newBalance;
        MarkAsUpdated();
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(AccountCode))
            throw new BusinessRuleViolationException(
                "ChartOfAccount.EmptyAccountCode",
                "Account code must not be empty.");

        if (string.IsNullOrWhiteSpace(AccountName))
            throw new BusinessRuleViolationException(
                "ChartOfAccount.EmptyAccountName",
                "Account name must not be empty.");

        if (!Enum.IsDefined(AccountType))
            throw new BusinessRuleViolationException(
                "ChartOfAccount.InvalidAccountType",
                $"Account type '{AccountType}' is not a valid account type.");

        if (ParentAccountId.HasValue && ParentAccountId.Value == Id)
            throw new BusinessRuleViolationException(
                "ChartOfAccount.SelfReferencingParent",
                "An account cannot be its own parent.");
    }
}
