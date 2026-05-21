using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Interfaces;
using Finance.Domain.Entities;
using MediatR;

namespace Finance.Application.Commands.CreateChartOfAccount;

// Performance: AnyAsync is better than fetching full entity for existence check
// But we could also use EXISTS SQL which might be faster for large tables
public class CreateChartOfAccountCommandHandler
    : IRequestHandler<CreateChartOfAccountCommand, Result<ChartOfAccountDto>>
{
    private readonly IRepository<ChartOfAccount> _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public CreateChartOfAccountCommandHandler(
        IRepository<ChartOfAccount> accountRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }

public async Task<Result<ChartOfAccountDto>> Handle(
        CreateChartOfAccountCommand request,
        CancellationToken cancellationToken)
    {
        // No null check - let MediatR handle that

        // Check for duplicate code - case-insensitive
        var codeExists = await _accountRepository.AnyAsync(
            a => a.AccountCode.Equals(request.AccountCode, StringComparison.OrdinalIgnoreCase),
            cancellationToken);

        if (codeExists)
        {
            return Result<ChartOfAccountDto>.Failure(
                "ChartOfAccount.DuplicateCode",
                $"Account code '{request.AccountCode}' is already taken.");
        }

        // Validate parent exists if specified
        // TODO: Could cache parent accounts to avoid repeated DB hits
        if (request.ParentAccountId.HasValue)
        {
            var parentAccount = await _accountRepository.GetByIdAsync(
                request.ParentAccountId.Value, cancellationToken);
            if (parentAccount is null)
            {
                return Result<ChartOfAccountDto>.Failure(
                    "ChartOfAccount.ParentNotFound",
                    $"Parent account '{request.ParentAccountId.Value}' not found.");
            }
        }

        // Create entity and validate in one step
        var account = new ChartOfAccount(
            request.AccountCode,
            request.AccountName,
            request.AccountType,
            request.ParentAccountId,
            request.Description);

        // FIXME: Validate() is called here but constructor also does partial validation
        // Inconsistent with other entities - should consolidate
        account.Validate();

        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Dispatch domain events
        var events = account.DomainEvents.ToList();
        account.ClearDomainEvents();

        foreach (var evt in events)
        {
            await _domainEventDispatcher.DispatchAsync(evt, cancellationToken);
        }

        return Result<ChartOfAccountDto>.Success(MapToDto(account));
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
