using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Enums;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Queries.GetFinancialSummary;
public class GetFinancialSummaryQueryHandler
    : IRequestHandler<GetFinancialSummaryQuery, Result<FinancialSummaryDto>>
{
    private readonly IRepository<ChartOfAccount> _accountRepository;
    private readonly IRepository<JournalEntry> _journalEntryRepository;
    public GetFinancialSummaryQueryHandler(
        IRepository<ChartOfAccount> accountRepository,
        IRepository<JournalEntry> journalEntryRepository)
    {
        _accountRepository = accountRepository;
        _journalEntryRepository = journalEntryRepository;
    }
public async Task<Result<FinancialSummaryDto>> Handle(
        GetFinancialSummaryQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.PeriodEnd < request.PeriodStart)
        {
            return Result<FinancialSummaryDto>.Failure(
                "GetFinancialSummary.InvalidPeriod",
                "Period end date must be on or after the period start date.");
        }

        var allAccounts = await _accountRepository.GetAllAsync(cancellationToken);
        var allJournalEntries = await _journalEntryRepository.GetAllAsync(cancellationToken);

        // Filter posted journal entries within the period
        var postedEntriesInPeriod = allJournalEntries
            .Where(je => je.Status == JournalEntryStatus.Posted
                         && je.EntryDate >= request.PeriodStart
                         && je.EntryDate <= request.PeriodEnd)
            .ToList();

        // Calculate period activity from posted entries
        var periodDebitsByAccount = postedEntriesInPeriod
            .SelectMany(je => je.Lines)
            .Where(l => l.Debit.Amount > 0)
            .GroupBy(l => l.AccountId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Debit.Amount));

        var periodCreditsByAccount = postedEntriesInPeriod
            .SelectMany(je => je.Lines)
            .Where(l => l.Credit.Amount > 0)
            .GroupBy(l => l.AccountId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Credit.Amount));

        // Aggregate account balances by type
        var totalRevenue = allAccounts
            .Where(a => a.AccountType == AccountType.Revenue && a.IsActive)
            .Sum(a => a.Balance.Amount);

        var totalExpenses = allAccounts
            .Where(a => a.AccountType == AccountType.Expense && a.IsActive)
            .Sum(a => a.Balance.Amount);

        var totalAssets = allAccounts
            .Where(a => a.AccountType == AccountType.Asset && a.IsActive)
            .Sum(a => a.Balance.Amount);

        var totalLiabilities = allAccounts
            .Where(a => a.AccountType == AccountType.Liability && a.IsActive)
            .Sum(a => a.Balance.Amount);

        var totalEquity = allAccounts
            .Where(a => a.AccountType == AccountType.Equity && a.IsActive)
            .Sum(a => a.Balance.Amount);

        var netIncome = totalRevenue - totalExpenses;

        var dto = new FinancialSummaryDto
        {
            Period = $"{request.PeriodStart:yyyy-MM-dd} to {request.PeriodEnd:yyyy-MM-dd}",
            TotalRevenue = totalRevenue,
            TotalExpenses = totalExpenses,
            NetIncome = netIncome,
            TotalAssets = totalAssets,
            TotalLiabilities = totalLiabilities,
            TotalEquity = totalEquity
        };

        return Result<FinancialSummaryDto>.Success(dto);
    }
}
