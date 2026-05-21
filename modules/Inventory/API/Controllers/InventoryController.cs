using AutoMapper;
using ERP.Application.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Domain.Common;
using ERP.Domain.Enums;
using Inventory.Application.Commands.CreateProduct;
using Inventory.Application.Commands.ProcessStockMovement;
using Inventory.Application.Commands.UpdateProduct;
using Inventory.Application.Queries.GetInventoryStatus;
using Inventory.Application.Queries.GetProductById;
using Inventory.Application.Queries.GetProducts;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Authorize(Policy = "InventoryRead")]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IMapper _mapper;

    public InventoryController(
        IMediator mediator,
        IWarehouseRepository warehouseRepository,
        IMapper mapper)
    {
        _mediator = mediator;
        _warehouseRepository = warehouseRepository;
        _mapper = mapper;
    }

    [HttpGet("products")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] ProductCategory? category = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetProductsQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Category = category,
            SearchTerm = searchTerm,
            IncludeInactive = includeInactive
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<PagedResult<ProductDto>>.Fail(
                result.ErrorDescription!,
                statusCode: 400));
        }

        return Ok(ApiResponse<PagedResult<ProductDto>>.Success(
            result.Value!,
            "Products retrieved successfully."));
    }
[HttpGet("products/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetProductByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(ApiResponse<ProductDto>.NotFound(
                result.ErrorDescription!));
        }

        return Ok(ApiResponse<ProductDto>.Success(
            result.Value!,
            "Product retrieved successfully."));
    }
[HttpPost("products")]
    [Authorize(Policy = "InventoryWrite")]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProduct(
        [FromBody] ERP.Application.DTOs.Inventory.CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateProductCommand
        {
            ProductCode = request.ProductCode,
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            UnitOfMeasure = request.UnitOfMeasure,
            UnitPrice = request.UnitPrice,
            Currency = request.Currency,
            ReorderLevel = request.ReorderLevel
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<ProductDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = result.Value!.Id },
            ApiResponse<ProductDto>.Success(
                result.Value,
                "Product created successfully.",
                201));
    }
[HttpPut("products/{id:guid}")]
    [Authorize(Policy = "InventoryWrite")]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(
        Guid id,
        [FromBody] ERP.Application.DTOs.Inventory.UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateProductCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            UnitOfMeasure = request.UnitOfMeasure,
            UnitPrice = request.UnitPrice,
            Currency = request.Currency,
            ReorderLevel = request.ReorderLevel,
            IsActive = request.IsActive
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.ErrorCode == "Product.NotFound")
            {
                return NotFound(ApiResponse<ProductDto>.NotFound(
                    result.ErrorDescription!));
            }

            return BadRequest(ApiResponse<ProductDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<ProductDto>.Success(
            result.Value!,
            "Product updated successfully."));
    }
[HttpPost("stock-movements")]
    [Authorize(Policy = "InventoryWrite")]
    [ProducesResponseType(typeof(ApiResponse<StockMovementDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<StockMovementDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<StockMovementDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ProcessStockMovement(
        [FromBody] ERP.Application.DTOs.Inventory.CreateStockMovementRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new ProcessStockMovementCommand
        {
            ProductId = request.ProductId,
            MovementType = request.MovementType,
            Quantity = request.Quantity,
            UnitCost = request.UnitCost,
            Currency = request.Currency,
            Reference = request.Reference,
            Notes = request.Notes,
            ProcessedBy = request.ProcessedBy,
            WarehouseId = request.WarehouseId
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.ErrorCode == "Product.NotFound")
            {
                return NotFound(ApiResponse<StockMovementDto>.NotFound(
                    result.ErrorDescription!));
            }

            return BadRequest(ApiResponse<StockMovementDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = result.Value!.ProductId },
            ApiResponse<StockMovementDto>.Success(
                result.Value,
                "Stock movement processed successfully.",
                201));
    }
[HttpGet("status")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InventoryStatusDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InventoryStatusDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetInventoryStatus(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] ProductCategory? category = null,
        [FromQuery] bool includeZeroStock = true,
        [FromQuery] bool needsReorderOnly = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetInventoryStatusQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Category = category,
            IncludeZeroStock = includeZeroStock,
            NeedsReorderOnly = needsReorderOnly
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<PagedResult<InventoryStatusDto>>.Fail(
                result.ErrorDescription!,
                statusCode: 400));
        }

        return Ok(ApiResponse<PagedResult<InventoryStatusDto>>.Success(
            result.Value!,
            "Inventory status retrieved successfully."));
    }
[HttpGet("warehouses")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<WarehouseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWarehouses(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var allWarehouses = await _warehouseRepository.GetAllAsync(cancellationToken);

        var warehouses = includeInactive
            ? allWarehouses
            : allWarehouses.Where(w => w.IsActive).ToList();

        var totalCount = warehouses.Count();
        var pagedItems = warehouses
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<IReadOnlyList<WarehouseDto>>(pagedItems);
        var pagedResult = new PagedResult<WarehouseDto>(dtos, totalCount, pageNumber, pageSize);

        return Ok(ApiResponse<PagedResult<WarehouseDto>>.Success(
            pagedResult,
            "Warehouses retrieved successfully."));
    }
[HttpGet("warehouses/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWarehouseById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id, cancellationToken);

        if (warehouse is null)
        {
            return NotFound(ApiResponse<WarehouseDto>.NotFound(
                $"Warehouse with ID '{id}' was not found."));
        }

        var dto = _mapper.Map<WarehouseDto>(warehouse);

        return Ok(ApiResponse<WarehouseDto>.Success(
            dto,
            "Warehouse retrieved successfully."));
    }
[HttpPost("warehouses")]
    [Authorize(Policy = "InventoryWrite")]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateWarehouse(
        [FromBody] ERP.Application.DTOs.Inventory.CreateWarehouseRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await _warehouseRepository.CodeExistsAsync(request.Code, cancellationToken: cancellationToken))
        {
            return BadRequest(ApiResponse<WarehouseDto>.Fail(
                $"Warehouse code '{request.Code}' already exists.",
                statusCode: 400));
        }

        var warehouse = new Warehouse(
            request.Code,
            request.Name,
            request.Location,
            request.Capacity);

        await _warehouseRepository.AddAsync(warehouse, cancellationToken);

        var dto = _mapper.Map<WarehouseDto>(warehouse);

        return CreatedAtAction(
            nameof(GetWarehouseById),
            new { id = warehouse.Id },
            ApiResponse<WarehouseDto>.Success(
                dto,
                "Warehouse created successfully.",
                201));
    }
}
