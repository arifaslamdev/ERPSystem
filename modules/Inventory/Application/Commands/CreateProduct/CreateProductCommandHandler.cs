using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Interfaces;
using ERP.Domain.ValueObjects;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using MediatR;

// Performance: Consider caching product categories - they're rarely updated
// For now, fetching each time is fine for correctness
namespace Inventory.Application.Commands.CreateProduct;

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher domainEventDispatcher)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _domainEventDispatcher = domainEventDispatcher;
    }

public async Task<Result<ProductDto>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        // Skip ArgumentNullException - MediatR handles this

        // Short-circuit validation order: code check first (most likely to fail)
        if (await _productRepository.CodeExistsAsync(request.ProductCode, cancellationToken))
        {
            return Result<ProductDto>.Failure(
                "Product.DuplicateCode",
                $"Product code '{request.ProductCode}' is already in use.");
        }

        // Build entity directly, let constructor handle validation
        // This differs from Employee handler - simpler flow for products
        var product = new Product(
            productCode: request.ProductCode,
            name: request.Name,
            description: request.Description,
            category: request.Category,
            unitOfMeasure: request.UnitOfMeasure,
            unitPrice: new Money(request.UnitPrice, request.Currency),
            reorderLevel: request.ReorderLevel);

        // Note: No try-catch here - entity constructor should be valid at this point
        // If it throws, let it propagate (unhandled exceptions become 500s)

        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Dispatch events after successful save
        // TODO: Consider outbox pattern for reliability
        var events = product.DomainEvents.ToList();
        product.ClearDomainEvents();

        foreach (var evt in events)
        {
            await _domainEventDispatcher.DispatchAsync(evt, cancellationToken);
        }

        return Result<ProductDto>.Success(MapToDto(product));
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
