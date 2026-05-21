namespace ERP.Domain.Events;
public class JournalEntryPostedEvent : DomainEventBase
{
public Guid JournalEntryId { get; }
public string Period { get; }
public decimal TotalDebit { get; }
public decimal TotalCredit { get; }
public string PostedBy { get; }
    public JournalEntryPostedEvent(
        Guid journalEntryId,
        string period,
        decimal totalDebit,
        decimal totalCredit,
        string postedBy)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID cannot be empty.", nameof(journalEntryId));
        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(postedBy);

        JournalEntryId = journalEntryId;
        Period = period;
        TotalDebit = totalDebit;
        TotalCredit = totalCredit;
        PostedBy = postedBy;
    }
}
