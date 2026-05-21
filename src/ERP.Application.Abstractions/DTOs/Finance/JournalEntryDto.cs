using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Finance;
public class JournalEntryDto
{
public Guid Id { get; set; }
public string EntryNumber { get; set; } = string.Empty;
public string Description { get; set; } = string.Empty;
public JournalEntryStatus Status { get; set; }
public DateTime EntryDate { get; set; }
public string Period { get; set; } = string.Empty;
public decimal TotalDebit { get; set; }
public decimal TotalCredit { get; set; }
public IReadOnlyList<JournalEntryLineDto> Lines { get; set; } = Array.Empty<JournalEntryLineDto>();
}
