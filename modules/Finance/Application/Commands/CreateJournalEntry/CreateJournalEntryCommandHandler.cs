using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Interfaces;
using ERP.Domain.ValueObjects;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Commands.CreateJournalEntry;
public class CreateJournalEntryCommandHandler
    : IRequestHandler<CreateJournalEntryCommand, Result<JournalEntryDto>>
{
    private readonly IRepository<JournalEntry> _journalEntryRepository;
    private readonly IRepository<ChartOfAccount> _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    public CreateJournalEntryCommandHandler(
        IRepository<JournalEntry> journalEntryRepository,
        IRepository<ChartOfAccount> accountRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _journalEntryRepository = journalEntryRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }
public async Task<Result<JournalEntryDto>> Handle(
        CreateJournalEntryCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Lines.Count < 2)
        {
            return Result<JournalEntryDto>.Failure(
                "JournalEntry.MinimumLinesRequired",
                "A journal entry must have at least two lines.");
        }

        var currency = "USD";

        foreach (var lineDto in request.Lines)
        {
            var account = await _accountRepository.GetByIdAsync(lineDto.AccountId, cancellationToken);
            if (account is null)
            {
                return Result<JournalEntryDto>.Failure(
                    "JournalEntry.AccountNotFound",
                    $"Account with ID '{lineDto.AccountId}' was not found.");
            }

            if (!account.IsActive)
            {
                return Result<JournalEntryDto>.Failure(
                    "JournalEntry.AccountInactive",
                    $"Account '{account.AccountCode} - {account.AccountName}' is not active.");
            }

            currency = account.Balance.Currency;
        }

        var entryNumber = await GenerateEntryNumberAsync(request.EntryDate, cancellationToken);

        var lines = request.Lines.Select(lineDto =>
            new JournalEntryLine(
                Guid.Empty,
                lineDto.AccountId,
                new Money(lineDto.Debit, currency),
                new Money(lineDto.Credit, currency),
                lineDto.Description)).ToList();

        JournalEntry journalEntry;
        try
        {
            journalEntry = new JournalEntry(
                entryNumber,
                request.Description,
                request.EntryDate,
                lines,
                currency);
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<JournalEntryDto>.Failure(ex.RuleName, ex.Message);
        }

        await _journalEntryRepository.AddAsync(journalEntry, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (journalEntry.DomainEvents.Count > 0)
        {
            await _domainEventDispatcher.DispatchAsync(journalEntry.DomainEvents, cancellationToken);
            journalEntry.ClearDomainEvents();
        }

        var dto = MapToDto(journalEntry);

        return Result<JournalEntryDto>.Success(dto);
    }
private async Task<string> GenerateEntryNumberAsync(DateTime entryDate, CancellationToken cancellationToken)
    {
        var datePrefix = $"JE-{entryDate:yyyyMMdd}-";

        // Use CountAsync instead of GetAllAsync for efficiency
        var existingCount = await _journalEntryRepository.CountAsync(
            e => e.EntryNumber.StartsWith(datePrefix),
            cancellationToken);

        var nextSequence = existingCount + 1;
        return $"{datePrefix}{nextSequence:D4}";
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
