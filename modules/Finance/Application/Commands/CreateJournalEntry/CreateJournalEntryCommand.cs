using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using MediatR;

namespace Finance.Application.Commands.CreateJournalEntry;
public class CreateJournalEntryCommand : IRequest<Result<JournalEntryDto>>
{
public string Description { get; init; } = string.Empty;
public DateTime EntryDate { get; init; }
public List<CreateJournalEntryLineDto> Lines { get; init; } = [];
}
public class CreateJournalEntryLineDto
{
public Guid AccountId { get; init; }
public decimal Debit { get; init; }
public decimal Credit { get; init; }
public string? Description { get; init; }
}
