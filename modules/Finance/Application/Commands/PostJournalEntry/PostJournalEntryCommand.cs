using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using MediatR;

namespace Finance.Application.Commands.PostJournalEntry;
public class PostJournalEntryCommand : IRequest<Result<JournalEntryDto>>
{
public Guid JournalEntryId { get; init; }
public Guid PostedBy { get; init; }
}
