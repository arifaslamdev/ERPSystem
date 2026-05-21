using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Application.Interfaces;
using ERP.Domain.Common;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Queries.GetChartOfAccounts;

public class GetChartOfAccountsQueryHandler
    : IRequestHandler<GetChartOfAccountsQuery, Result<PagedResult<ChartOfAccountDto>>>
{
    private readonly IRepository<ChartOfAccount> _accountRepo;
    private readonly ICacheService _cache;

    public GetChartOfAccountsQueryHandler(
        IRepository<ChartOfAccount> accountRepo,
        ICacheService cache)
    {
        _accountRepo = accountRepo;
        _cache = cache;
    }

    public async Task<Result<PagedResult<ChartOfAccountDto>>> Handle(
        GetChartOfAccountsQuery request,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var cacheKey = $"coa:p{request.PageNumber}:s{request.PageSize}:t{request.AccountType}:q{request.SearchTerm}";

        if (await _cache.GetAsync<PagedResult<ChartOfAccountDto>>(cacheKey, ct) is { } cached)
            return Result<PagedResult<ChartOfAccountDto>>.Success(cached);

        var accounts = await _accountRepo.GetAllAsync(ct);
        var query = accounts.AsQueryable();

        if (request.AccountType.HasValue)
            query = query.Where(a => a.AccountType == request.AccountType.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToUpperInvariant();
            query = query.Where(a =>
                a.AccountCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                a.AccountName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var total = query.Count();
        var pageNum = Math.Max(request.PageNumber, 1);
        var pageSz = Math.Clamp(request.PageSize, 1, 100);

        var items = query
            .OrderBy(a => a.AccountCode)
            .Skip((pageNum - 1) * pageSz)
            .Take(pageSz)
            .Select(MapToDto)
            .ToList();

        var result = new PagedResult<ChartOfAccountDto>(items, total, pageNum, pageSz);

        await _cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), ct);
        return Result<PagedResult<ChartOfAccountDto>>.Success(result);
    }

    private static ChartOfAccountDto MapToDto(ChartOfAccount a) => new()
    {
        Id = a.Id,
        AccountCode = a.AccountCode,
        AccountName = a.AccountName,
        AccountType = a.AccountType,
        ParentAccountId = a.ParentAccountId,
        IsActive = a.IsActive,
        Balance = a.Balance.Amount
    };
}