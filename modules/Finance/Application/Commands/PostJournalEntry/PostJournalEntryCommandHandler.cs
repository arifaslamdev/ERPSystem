using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Enums;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Commands.PostJournalEntry;

// Complex handler - posts entry AND updates account balances
// Consider splitting into separate steps for better error handling
// Currently if balance update fails, entry is already posted
public class PostJournalEntryCommandHandler
    : IRequestHandler<PostJournalEntryCommand, Result<JournalEntryDto>>
{
    private readonly IRepository<JournalEntry> _journalEntryRepository;
    private readonly IRepository<ChartOfAccount> _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PostJournalEntryCommandHandler(
        IRepository<JournalEntry> journalEntryRepository,
        IRepository<ChartOfAccount> accountRepository,
        IUnitOfWork unitOfWork)
    {
        _journalEntryRepository = journalEntryRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
    }

public async Task<Result<JournalEntryDto>> Handle(
        PostJournalEntryCommand request,
        CancellationToken cancellationToken)
    {
        // Validate input
        if (request.JournalEntryId == Guid.Empty)
            return Result<JournalEntryDto>.Failure("PostJournalEntry.EmptyId", "Entry ID is required.");

        if (request.PostedBy == Guid.Empty)
            return Result<JournalEntryDto>.Failure("PostJournalEntry.EmptyPostedBy", "PostedBy is required.");

        var journalEntry = await _journalEntryRepository.GetByIdAsync(
            request.JournalEntryId, cancellationToken);

        if (journalEntry is null)
        {
            return Result<JournalEntryDto>.Failure(
                "PostJournalEntry.NotFound",
                $"Entry '{request.JournalEntryId}' not found.");
        }

        // Pre-validate all accounts before mutating journal state to avoid partial updates.
        var accountsById = new Dictionary<Guid, ChartOfAccount>();
        foreach (var accountId in journalEntry.Lines.Select(l => l.AccountId).Distinct())
        {
            var account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
            if (account is null)
            {
                return Result<JournalEntryDto>.Failure(
                    "PostJournalEntry.AccountNotFound",
                    $"Account '{accountId}' in entry line not found.");
            }
            accountsById[accountId] = account;
        }

        try
        {
            journalEntry.Post(request.PostedBy);
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<JournalEntryDto>.Failure(ex.RuleName, ex.Message);
        }

        foreach (var line in journalEntry.Lines)
        {
            var account = accountsById[line.AccountId];

            // Determine transaction direction
            var transactionType = line.Debit.Amount > 0
                ? TransactionType.Debit
                : TransactionType.Credit;
            var amount = line.Debit.Amount > 0 ? line.Debit.Amount : line.Credit.Amount;

            account.UpdateBalance(amount, transactionType);
            await _accountRepository.UpdateAsync(account, cancellationToken);
        }

        await _journalEntryRepository.UpdateAsync(journalEntry, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<JournalEntryDto>.Success(MapToDto(journalEntry));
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
