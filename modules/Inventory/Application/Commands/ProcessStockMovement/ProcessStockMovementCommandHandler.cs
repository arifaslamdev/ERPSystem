using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Interfaces;
using ERP.Domain.ValueObjects;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using MediatR;

namespace Inventory.Application.Commands.ProcessStockMovement;
public class ProcessStockMovementCommandHandler
    : IRequestHandler<ProcessStockMovementCommand, Result<StockMovementDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    public ProcessStockMovementCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }
public async Task<Result<StockMovementDto>> Handle(
        ProcessStockMovementCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);

        if (product is null)
        {
            return Result<StockMovementDto>.Failure(
                "Product.NotFound",
                $"Product with ID '{request.ProductId}' was not found.");
        }

        if (!product.IsActive)
        {
            return Result<StockMovementDto>.Failure(
                "Product.Inactive",
                $"Product '{product.ProductCode}' is inactive and cannot process stock movements.");
        }

        Money unitCost;
        try
        {
            unitCost = new Money(request.UnitCost, request.Currency);
        }
        catch (ArgumentException ex)
        {
            return Result<StockMovementDto>.Failure(
                "StockMovement.InvalidCurrency",
                ex.Message);
        }

        StockMovement movement;
        try
        {
            movement = new StockMovement(
                productId: request.ProductId,
                movementType: request.MovementType,
                quantity: request.Quantity,
                unitCost: unitCost,
                reference: request.Reference,
                notes: request.Notes,
                movementDate: null,
                processedBy: request.ProcessedBy);
        }
        catch (ArgumentException ex)
        {
            return Result<StockMovementDto>.Failure(
                "StockMovement.ValidationError",
                ex.Message);
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<StockMovementDto>.Failure(ex.RuleName, ex.Message);
        }

        try
        {
            product.UpdateStock(
                quantity: request.Quantity,
                type: request.MovementType,
                warehouseId: request.WarehouseId,
                reason: request.Notes ?? request.MovementType.ToString(),
                adjustedBy: request.ProcessedBy?.ToString() ?? "System");
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<StockMovementDto>.Failure(ex.RuleName, ex.Message);
        }

        product.AddStockMovement(movement);

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (product.DomainEvents.Count > 0)
        {
            await _domainEventDispatcher.DispatchAsync(product.DomainEvents, cancellationToken);
            product.ClearDomainEvents();
        }

        var dto = MapToDto(movement, product);

        return Result<StockMovementDto>.Success(dto);
    }
    private static StockMovementDto MapToDto(StockMovement movement, Product product) => new()
    {
        Id = movement.Id,
        ProductId = movement.ProductId,
        ProductCode = product.ProductCode,
        ProductName = product.Name,
        MovementType = movement.MovementType,
        Quantity = movement.Quantity,
        UnitCost = movement.UnitCost.Amount,
        Reference = movement.Reference,
        Notes = movement.Notes,
        MovementDate = movement.MovementDate
    };
}
