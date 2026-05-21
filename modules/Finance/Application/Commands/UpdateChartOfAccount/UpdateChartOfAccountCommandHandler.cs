using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Commands.UpdateChartOfAccount;
public class UpdateChartOfAccountCommandHandler
    : IRequestHandler<UpdateChartOfAccountCommand, Result<ChartOfAccountDto>>
{
    private readonly IRepository<ChartOfAccount> _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    public UpdateChartOfAccountCommandHandler(
        IRepository<ChartOfAccount> accountRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }
public async Task<Result<ChartOfAccountDto>> Handle(
        UpdateChartOfAccountCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var account = await _accountRepository.GetByIdAsync(request.Id, cancellationToken);

        if (account is null)
        {
            return Result<ChartOfAccountDto>.Failure(
                "UpdateChartOfAccount.NotFound",
                $"Account with ID '{request.Id}' was not found.");
        }

        account.UpdateDetails(
            request.AccountName,
            request.AccountType,
            request.ParentAccountId,
            request.Description);

        if (request.IsActive && !account.IsActive)
        {
            account.Activate();
        }
        else if (!request.IsActive && account.IsActive)
        {
            account.Deactivate();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (account.DomainEvents.Count > 0)
        {
            await _domainEventDispatcher.DispatchAsync(account.DomainEvents, cancellationToken);
            account.ClearDomainEvents();
        }

        var dto = MapToDto(account);

        return Result<ChartOfAccountDto>.Success(dto);
    }

    private static ChartOfAccountDto MapToDto(ChartOfAccount account) => new()
    {
        Id = account.Id,
        AccountCode = account.AccountCode,
        AccountName = account.AccountName,
        AccountType = account.AccountType,
        ParentAccountId = account.ParentAccountId,
        IsActive = account.IsActive,
        Balance = account.Balance.Amount
    };
}
