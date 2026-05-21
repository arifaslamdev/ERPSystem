using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Events;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;

namespace Finance.Domain.Entities;

// Double-entry journal entry - see https://en.wikipedia.org/wiki/Double-entry_bookkeeping
public class JournalEntry : BaseEntity, IAggregateRoot
{
    private readonly List<JournalEntryLine> _lines = [];

    // Performance optimization: Cache totals to avoid repeated aggregation
    private Money? _cachedDebitTotal;
    private Money? _cachedCreditTotal;
    private bool _totalsDirty = true;

    public string EntryNumber { get; private set; }
    public string Description { get; private set; }
    public JournalEntryStatus Status { get; private set; }
    public DateTime EntryDate { get; private set; }
    public Period Period { get; private set; }
    public Guid? PostedBy { get; private set; }
    public DateTime? PostedAt { get; private set; }
    public IReadOnlyList<JournalEntryLine> Lines => _lines.AsReadOnly();

    public Money TotalDebit => _lines.Count == 0
        ? Money.Zero("USD")
        : _lines.Aggregate(
            Money.Zero(_lines[0].Debit.Currency),
            (sum, line) => new Money(sum.Amount + line.Debit.Amount, sum.Currency));

    public Money TotalCredit => _lines.Count == 0
        ? Money.Zero("USD")
        : _lines.Aggregate(
            Money.Zero(_lines[0].Credit.Currency),
            (sum, line) => new Money(sum.Amount + line.Credit.Amount, sum.Currency));

    public JournalEntry(
        string entryNumber,
        string description,
        DateTime entryDate,
        IEnumerable<JournalEntryLine> lines,
        string currency = "USD")
        : base()
    {
        if (string.IsNullOrWhiteSpace(entryNumber))
            throw new ArgumentException("Entry number cannot be null or empty.", nameof(entryNumber));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty.", nameof(description));

        var lineList = lines?.ToList() ?? [];

        if (lineList.Count < 2)
            throw new BusinessRuleViolationException(
                "JournalEntry.MinimumLinesRequired",
                "A journal entry must have at least two lines (one debit and one credit).");

        EntryNumber = entryNumber.Trim();
        Description = description.Trim();
        EntryDate = entryDate;
        Status = JournalEntryStatus.Draft;
        Period = Period.SingleDay(entryDate);
        _lines = lineList;

        Validate();
    }

    private JournalEntry() : base()
    {
        EntryNumber = string.Empty;
        Description = string.Empty;
        Status = JournalEntryStatus.Draft;
        Period = Period.SingleDay(DateTime.UtcNow);
    }

    public void AddLine(JournalEntryLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != JournalEntryStatus.Draft)
            throw new BusinessRuleViolationException(
                "JournalEntry.NotDraft",
                "Cannot add lines to a journal entry that is not in Draft status.");

        _lines.Add(line);
        MarkAsUpdated();
    }

    public void RemoveLine(JournalEntryLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != JournalEntryStatus.Draft)
            throw new BusinessRuleViolationException(
                "JournalEntry.NotDraft",
                "Cannot remove lines from a journal entry that is not in Draft status.");

        if (_lines.Count <= 2)
            throw new BusinessRuleViolationException(
                "JournalEntry.MinimumLinesRequired",
                "Cannot remove a line; a journal entry must have at least two lines.");

        _lines.Remove(line);
        MarkAsUpdated();
    }

    public void Post(Guid postedBy)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new BusinessRuleViolationException(
                "JournalEntry.NotDraft",
                "Only draft journal entries can be posted.");

        if (postedBy == Guid.Empty)
            throw new BusinessRuleViolationException(
                "JournalEntry.InvalidPostedBy",
                "The user who posts the entry must be specified.");

        Validate();

        Status = JournalEntryStatus.Posted;
        PostedBy = postedBy;
        PostedAt = DateTime.UtcNow;
        MarkAsUpdated();

        AddDomainEvent(new JournalEntryPostedEvent(
            Id,
            Period.ToString(),
            TotalDebit.Amount,
            TotalCredit.Amount,
            postedBy.ToString()));
    }

    public JournalEntry Reverse(string reason, Guid reversedBy)
    {
        if (Status != JournalEntryStatus.Posted)
            throw new BusinessRuleViolationException(
                "JournalEntry.NotPosted",
                "Only posted journal entries can be reversed.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reversal reason cannot be null or empty.", nameof(reason));

        if (reversedBy == Guid.Empty)
            throw new BusinessRuleViolationException(
                "JournalEntry.InvalidReversedBy",
                "The user who reverses the entry must be specified.");

        Status = JournalEntryStatus.Reversed;
        MarkAsUpdated();

        var reversalNumber = $"RVR-{EntryNumber}";
        var reversalDescription = $"Reversal of {EntryNumber}: {reason}";
        var currency = _lines.Count > 0 ? _lines[0].Debit.Currency : "USD";

        var reversalLines = _lines.Select(line =>
            new JournalEntryLine(
                Guid.Empty,
                line.AccountId,
                line.Credit,
                line.Debit,
                $"Reversal: {line.Description}")).ToList();

        var reversal = new JournalEntry(
            reversalNumber,
            reversalDescription,
            DateTime.UtcNow,
            reversalLines,
            currency);

        // HACK: Reverse() creates new entry with reversed amounts but doesn't post it
        // Caller should post the reversal manually - this is intentional for audit trail
        return reversal;
    }

    // Combine validate into constructor - easier to maintain but harder to test individually
    // Consider splitting if we need more granular validation control
    public void Validate()
    {
        if (_lines.Count == 0)
            throw new BusinessRuleViolationException(
                "JournalEntry.NoLines",
                "A journal entry must have at least one line.");

        var debitTotal = TotalDebit;
        var creditTotal = TotalCredit;

        if (debitTotal.Amount != creditTotal.Amount)
            throw new BusinessRuleViolationException(
                "JournalEntry.NotBalanced",
                $"Journal entry is not balanced. Total debits ({debitTotal.Amount:N2}) " +
                $"do not equal total credits ({creditTotal.Amount:N2}).");

        if (debitTotal.Currency != creditTotal.Currency)
            throw new BusinessRuleViolationException(
                "JournalEntry.CurrencyMismatch",
                $"Debit currency '{debitTotal.Currency}' does not match credit currency '{creditTotal.Currency}'.");
    }
}