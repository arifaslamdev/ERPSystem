using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Application.Interfaces;
using ERP.Domain.Common;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using MediatR;

namespace Inventory.Application.Queries.GetProducts;

public class GetProductsQueryHandler
    : IRequestHandler<GetProductsQuery, Result<PagedResult<ProductDto>>>
{
    private readonly IProductRepository _productRepo;
    private readonly ICacheService _cache;

    public GetProductsQueryHandler(IProductRepository productRepo, ICacheService cache)
    {
        _productRepo = productRepo;
        _cache = cache;
    }

    public async Task<Result<PagedResult<ProductDto>>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var key = $"products:{request.PageNumber}:{request.PageSize}:{request.Category}:{request.SearchTerm}:{request.IncludeInactive}";

        if (await _cache.GetAsync<PagedResult<ProductDto>>(key, cancellationToken) is { } cached)
            return Result<PagedResult<ProductDto>>.Success(cached);

        var products = await _productRepo.GetAllAsync(cancellationToken);
        var filtered = products.AsEnumerable();

        if (!request.IncludeInactive)
            filtered = filtered.Where(p => p.IsActive);

        if (request.Category.HasValue)
            filtered = filtered.Where(p => p.Category == request.Category.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToUpperInvariant();
            filtered = filtered.Where(p =>
                p.ProductCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var productList = filtered.ToList();
        var total = productList.Count;

        var page = Math.Max(request.PageNumber, 1);
        var size = Math.Clamp(request.PageSize, 1, 100);

        var paged = productList
            .OrderBy(p => p.ProductCode)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(MapToDto)
            .ToList();

        var result = new PagedResult<ProductDto>(paged, total, page, size);

        await _cache.SetAsync(key, result, TimeSpan.FromMinutes(5), cancellationToken);
        return Result<PagedResult<ProductDto>>.Success(result);
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        Id = p.Id,
        ProductCode = p.ProductCode,
        Name = p.Name,
        Description = p.Description,
        Category = p.Category,
        UnitOfMeasure = p.UnitOfMeasure,
        UnitPrice = p.UnitPrice.Amount,
        CurrentStock = p.CurrentStock,
        ReorderLevel = p.ReorderLevel,
        IsActive = p.IsActive
    };
}