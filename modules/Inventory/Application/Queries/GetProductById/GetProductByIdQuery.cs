using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using MediatR;

namespace Inventory.Application.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>;