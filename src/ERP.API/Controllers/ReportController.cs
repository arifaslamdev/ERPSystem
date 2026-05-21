using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Reporting;
using ERP.Domain.Common;
using Finance.Application.Queries.GetFinancialSummary;
using Inventory.Application.Queries.GetInventoryStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces("application/json")]
public class ReportController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ReportController> _logger;
    public ReportController(IMediator mediator, ILogger<ReportController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    /// An <see cref="ApiResponse{T}"/> containing the <see cref="FinancialSummaryDto"/>
    /// with aggregated financial metrics for the requested period.
    /// </returns>
    /// <response code="200">Financial summary retrieved successfully.</response>
    /// <response code="400">Invalid report parameters or validation failure.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpGet("financial-summary")]
    [ProducesResponseType(typeof(ApiResponse<FinancialSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<FinancialSummaryDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<FinancialSummaryDto>>> GetFinancialSummary(
        [FromQuery] FinancialReportRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Retrieving financial summary for period {StartDate} to {EndDate}",
            request.Period.Start,
            request.Period.End);

        var query = new GetFinancialSummaryQuery
        {
            PeriodStart = request.Period.Start,
            PeriodEnd = request.Period.End
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            _logger.LogWarning(
                "Financial summary query failed: {ErrorCode} - {ErrorDescription}",
                result.ErrorCode,
                result.ErrorDescription);

            return BadRequest(ApiResponse<FinancialSummaryDto>.Fail(
                result.ErrorDescription ?? "Failed to retrieve financial summary.",
                new List<string> { result.ErrorCode ?? "QUERY_FAILED" },
                StatusCodes.Status400BadRequest));
        }

        return Ok(ApiResponse<FinancialSummaryDto>.Success(
            result.Value!,
            "Financial summary retrieved successfully."));
    }
    /// An <see cref="ApiResponse{T}"/> containing a <see cref="PagedResult{T}"/>
    /// of <see cref="InventoryStatusDto"/> items with current stock status.
    /// </returns>
    /// <response code="200">Inventory status retrieved successfully.</response>
    /// <response code="400">Invalid report parameters or validation failure.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpGet("inventory-status")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InventoryStatusDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InventoryStatusDto>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<PagedResult<InventoryStatusDto>>>> GetInventoryStatus(
        [FromQuery] InventoryReportRequest request,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Retrieving inventory status report. Category: {Category}, IncludeZeroStock: {IncludeZeroStock}",
            request.Category?.ToString() ?? "All",
            request.IncludeZeroStock);

        var query = new GetInventoryStatusQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Category = request.Category,
            IncludeZeroStock = request.IncludeZeroStock
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            _logger.LogWarning(
                "Inventory status query failed: {ErrorCode} - {ErrorDescription}",
                result.ErrorCode,
                result.ErrorDescription);

            return BadRequest(ApiResponse<PagedResult<InventoryStatusDto>>.Fail(
                result.ErrorDescription ?? "Failed to retrieve inventory status.",
                new List<string> { result.ErrorCode ?? "QUERY_FAILED" },
                StatusCodes.Status400BadRequest));
        }

        return Ok(ApiResponse<PagedResult<InventoryStatusDto>>.Success(
            result.Value!,
            "Inventory status retrieved successfully."));
    }
}
