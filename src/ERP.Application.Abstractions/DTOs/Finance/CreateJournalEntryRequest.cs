namespace ERP.Application.DTOs.Finance;
public sealed record CreateJournalEntryRequest
{
public string Description { get; set; } = string.Empty;
public DateTime EntryDate { get; set; }
public List<CreateJournalEntryLineRequest> Lines { get; set; } = [];
}
