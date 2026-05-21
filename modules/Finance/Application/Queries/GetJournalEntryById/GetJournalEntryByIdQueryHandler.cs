using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Queries.GetJournalEntryById;
public class GetJournalEntryByIdQueryHandler
    : IRequestHandler<GetJournalEntryByIdQuery, Result<JournalEntryDto>>
{
    private readonly IRepository<JournalEntry> _journalEntryRepository;
    public GetJournalEntryByIdQueryHandler(IRepository<JournalEntry> journalEntryRepository)
    {
        _journalEntryRepository = journalEntryRepository;
    }
public async Task<Result<JournalEntryDto>> Handle(
        GetJournalEntryByIdQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Id == Guid.Empty)
        {
            return Result<JournalEntryDto>.Failure(
                "GetJournalEntryById.EmptyId",
                "Journal entry ID cannot be empty.");
        }

        // Repository includes Lines (and then Account) via eager loading
        var journalEntry = await _journalEntryRepository.GetByIdAsync(request.Id, cancellationToken);

        if (journalEntry is null)
        {
            return Result<JournalEntryDto>.Failure(
                "GetJournalEntryById.NotFound",
                $"Journal entry with ID '{request.Id}' was not found.");
        }

        var dto = MapToDto(journalEntry);

        return Result<JournalEntryDto>.Success(dto);
    }

    private static JournalEntryDto MapToDto(JournalEntry entry) => new()
    {
        Id = entry.Id,
        EntryNumber = entry.EntryNumber,
        Description = entry.Description,
        Status = entry.Status,
        EntryDate = entry.EntryDate,
        Period = entry.Period.ToString(),
        TotalDebit = entry.TotalDebit.Amount,
        TotalCredit = entry.TotalCredit.Amount,
        Lines = entry.Lines.Select(line => new JournalEntryLineDto
        {
            Id = line.Id,
            AccountId = line.AccountId,
            AccountCode = line.Account?.AccountCode ?? string.Empty,
            AccountName = line.Account?.AccountName ?? string.Empty,
            Debit = line.Debit.Amount,
            Credit = line.Credit.Amount,
            Description = line.Description
        }).ToList()
    };
}
