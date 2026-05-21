using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Common;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using MediatR;

namespace Inventory.Application.Queries.GetInventoryStatus;
public class GetInventoryStatusQueryHandler
    : IRequestHandler<GetInventoryStatusQuery, Result<PagedResult<InventoryStatusDto>>>
{
    private readonly IProductRepository _productRepository;
    public GetInventoryStatusQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
public async Task<Result<PagedResult<InventoryStatusDto>>> Handle(
        GetInventoryStatusQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Get all products from the repository
        var allProducts = await _productRepository.GetAllAsync(cancellationToken);

        // Apply filters
        var filteredProducts = allProducts.AsEnumerable();

        // Only include active products in the status report
        filteredProducts = filteredProducts.Where(p => p.IsActive);

        // Filter by category
        if (request.Category.HasValue)
        {
            filteredProducts = filteredProducts.Where(p => p.Category == request.Category.Value);
        }

        // Filter out zero-stock products if requested
        if (!request.IncludeZeroStock)
        {
            filteredProducts = filteredProducts.Where(p => p.CurrentStock > 0);
        }

        // Filter to only products needing reorder if requested
        if (request.NeedsReorderOnly)
        {
            filteredProducts = filteredProducts.Where(p => p.NeedsReorder);
        }

        // Materialize filtered results for counting and pagination
        var materializedProducts = filteredProducts.ToList();
        var totalCount = materializedProducts.Count;

        // Apply pagination
        var effectivePageNumber = Math.Max(request.PageNumber, 1);
        var effectivePageSize = Math.Clamp(request.PageSize, 1, 100);

        // Sort: products needing reorder first, then by product code
        var pagedProducts = materializedProducts
            .OrderBy(p => p.NeedsReorder ? 0 : 1)
            .ThenBy(p => p.ProductCode)
            .Skip((effectivePageNumber - 1) * effectivePageSize)
            .Take(effectivePageSize)
            .ToList();

        // Map to DTOs with computed TotalValue and NeedsReorder
        var dtos = pagedProducts.Select(MapToDto).ToList();

        // Build paged result
        var pagedResult = new PagedResult<InventoryStatusDto>(
            dtos,
            totalCount,
            effectivePageNumber,
            effectivePageSize);

        return Result<PagedResult<InventoryStatusDto>>.Success(pagedResult);
    }
    private static InventoryStatusDto MapToDto(Product product)
    {
        var totalValue = product.UnitPrice * product.CurrentStock;

        return new InventoryStatusDto
        {
            ProductId = product.Id,
            ProductCode = product.ProductCode,
            ProductName = product.Name,
            CurrentStock = product.CurrentStock,
            UnitPrice = product.UnitPrice.Amount,
            TotalValue = totalValue.Amount,
            ReorderLevel = product.ReorderLevel,
            NeedsReorder = product.NeedsReorder
        };
    }
}
