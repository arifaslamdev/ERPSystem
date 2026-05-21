using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Interfaces;
using ERP.Domain.ValueObjects;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using MediatR;

namespace Inventory.Application.Commands.UpdateProduct;
public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }
public async Task<Result<ProductDto>> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
        {
            return Result<ProductDto>.Failure(
                "Product.NotFound",
                $"Product with ID '{request.Id}' was not found.");
        }

        Money unitPrice;
        try
        {
            unitPrice = new Money(request.UnitPrice, request.Currency);
        }
        catch (ArgumentException ex)
        {
            return Result<ProductDto>.Failure(
                "Product.InvalidCurrency",
                ex.Message);
        }

        try
        {
            product.UpdateDetails(
                name: request.Name,
                description: request.Description,
                category: request.Category,
                unitOfMeasure: request.UnitOfMeasure,
                unitPrice: unitPrice,
                reorderLevel: request.ReorderLevel,
                isActive: request.IsActive);
        }
        catch (ArgumentException ex)
        {
            return Result<ProductDto>.Failure(
                "Product.ValidationError",
                ex.Message);
        }
        catch (ERP.Domain.Exceptions.BusinessRuleViolationException ex)
        {
            return Result<ProductDto>.Failure(ex.RuleName, ex.Message);
        }

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (product.DomainEvents.Count > 0)
        {
            await _domainEventDispatcher.DispatchAsync(product.DomainEvents, cancellationToken);
            product.ClearDomainEvents();
        }

        var dto = MapToDto(product);

        return Result<ProductDto>.Success(dto);
    }
    private static ProductDto MapToDto(Product product) => new()
    {
        Id = product.Id,
        ProductCode = product.ProductCode,
        Name = product.Name,
        Description = product.Description,
        Category = product.Category,
        UnitOfMeasure = product.UnitOfMeasure,
        UnitPrice = product.UnitPrice.Amount,
        CurrentStock = product.CurrentStock,
        ReorderLevel = product.ReorderLevel,
        IsActive = product.IsActive
    };
}
