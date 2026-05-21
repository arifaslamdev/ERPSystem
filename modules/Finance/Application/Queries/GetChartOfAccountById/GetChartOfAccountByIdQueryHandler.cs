using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Queries.GetChartOfAccountById;

public class GetChartOfAccountByIdQueryHandler
    : IRequestHandler<GetChartOfAccountByIdQuery, Result<ChartOfAccountDto>>
{
    private readonly IRepository<ChartOfAccount> _repository;

    public GetChartOfAccountByIdQueryHandler(IRepository<ChartOfAccount> repository)
    {
        _repository = repository;
    }

    public async Task<Result<ChartOfAccountDto>> Handle(
        GetChartOfAccountByIdQuery request,
        CancellationToken cancellationToken)
    {
        var account = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (account is null)
        {
            return Result<ChartOfAccountDto>.Failure(
                "ChartOfAccount.NotFound",
                $"Account with ID '{request.Id}' was not found.");
        }

        var dto = new ChartOfAccountDto
        {
            Id = account.Id,
            AccountCode = account.AccountCode,
            AccountName = account.AccountName,
            AccountType = account.AccountType,
            ParentAccountId = account.ParentAccountId,
            IsActive = account.IsActive,
            Balance = account.Balance.Amount
        };

        return Result<ChartOfAccountDto>.Success(dto);
    }
}