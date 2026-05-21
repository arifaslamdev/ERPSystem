using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Common;
using ERP.Domain.Enums;
using MediatR;

namespace Inventory.Application.Queries.GetInventoryStatus;
public class GetInventoryStatusQuery : IRequest<Result<PagedResult<InventoryStatusDto>>>
{
public int PageNumber { get; init; } = 1;
public int PageSize { get; init; } = 10;
public ProductCategory? Category { get; init; }
public bool IncludeZeroStock { get; init; } = true;
public bool NeedsReorderOnly { get; init; }
}
