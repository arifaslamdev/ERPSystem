using ERP.Domain.Common;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;

namespace Finance.Domain.Entities;

// Single line in a journal entry - either debit OR credit, not both
public class JournalEntryLine : BaseEntity
{
    public Guid JournalEntryId { get; private set; }
    public Guid AccountId { get; private set; }
    public Money Debit { get; private set; }
    public Money Credit { get; private set; }
    public string? Description { get; private set; }
    public JournalEntry? JournalEntry { get; private set; }
    public ChartOfAccount? Account { get; private set; }

    public JournalEntryLine(
        Guid journalEntryId,
        Guid accountId,
        Money debit,
        Money credit,
        string? description = null)
        : base()
    {
        if (accountId == Guid.Empty)
            throw new ArgumentException("Account ID cannot be empty.", nameof(accountId));

        ValidateLineAmounts(debit, credit);

        JournalEntryId = journalEntryId;
        AccountId = accountId;
        Debit = debit;
        Credit = credit;
        Description = description?.Trim();
    }

    private JournalEntryLine() : base()
    {
        Debit = Money.Zero("USD");
        Credit = Money.Zero("USD");
    }

    private static void ValidateLineAmounts(Money debit, Money credit)
    {
        var hasDebit = debit.Amount > 0;
        var hasCredit = credit.Amount > 0;

        if (!hasDebit && !hasCredit)
            throw new BusinessRuleViolationException(
                "JournalEntryLine.NoAmount",
                "A journal entry line must have either a debit or a credit amount.");

        if (hasDebit && hasCredit)
            throw new BusinessRuleViolationException(
                "JournalEntryLine.BothDebitAndCredit",
                "A journal entry line cannot have both debit and credit amounts. " +
                "Use separate lines for debits and credits.");

        if (debit.Currency != credit.Currency)
            throw new BusinessRuleViolationException(
                "JournalEntryLine.CurrencyMismatch",
                $"Debit currency '{debit.Currency}' does not match credit currency '{credit.Currency}'. " +
                "All amounts within a line must be in the same currency.");
    }
}