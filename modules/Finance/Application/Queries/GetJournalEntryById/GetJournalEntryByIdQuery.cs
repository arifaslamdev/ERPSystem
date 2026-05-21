using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using MediatR;

namespace Finance.Application.Queries.GetJournalEntryById;
public class GetJournalEntryByIdQuery : IRequest<Result<JournalEntryDto>>
{
public Guid Id { get; init; }
}
