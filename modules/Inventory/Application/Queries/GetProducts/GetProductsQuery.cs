using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Common;
using ERP.Domain.Enums;
using MediatR;

namespace Inventory.Application.Queries.GetProducts;
public class GetProductsQuery : IRequest<Result<PagedResult<ProductDto>>>
{
public int PageNumber { get; init; } = 1;
public int PageSize { get; init; } = 10;
public ProductCategory? Category { get; init; }
public string? SearchTerm { get; init; }
public bool IncludeInactive { get; init; }
}
