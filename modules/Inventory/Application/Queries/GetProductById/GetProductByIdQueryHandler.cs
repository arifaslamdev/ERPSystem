using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Interfaces;
using Inventory.Domain.Entities;
using MediatR;

namespace Inventory.Application.Queries.GetProductById;

public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
{
    private readonly IRepository<Product> _repository;

    public GetProductByIdQueryHandler(IRepository<Product> repository)
    {
        _repository = repository;
    }

    public async Task<Result<ProductDto>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
        {
            return Result<ProductDto>.Failure(
                "Product.NotFound",
                $"Product with ID '{request.Id}' was not found.");
        }

        var dto = new ProductDto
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

        return Result<ProductDto>.Success(dto);
    }
}