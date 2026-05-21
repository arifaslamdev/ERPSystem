using ERP.Application.Common;
using ERP.Application.DTOs.Finance;
using ERP.Domain.Enums;
using Finance.Application.Commands.CreateChartOfAccount;
using Finance.Application.Commands.CreateJournalEntry;
using Finance.Application.Commands.PostJournalEntry;
using Finance.Application.Commands.UpdateChartOfAccount;
using Finance.Application.Queries.GetChartOfAccountById;
using Finance.Application.Queries.GetChartOfAccounts;
using Finance.Application.Queries.GetFinancialSummary;
using Finance.Application.Queries.GetJournalEntryById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERP.Domain.Common;

namespace Finance.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Authorize(Policy = "FinanceRead")]
public class FinanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public FinanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("accounts")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ChartOfAccountDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ChartOfAccountDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAccounts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] AccountType? accountType = null,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetChartOfAccountsQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            AccountType = accountType,
            SearchTerm = searchTerm
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<PagedResult<ChartOfAccountDto>>.Fail(
                result.ErrorDescription!,
                statusCode: 400));
        }

        return Ok(ApiResponse<PagedResult<ChartOfAccountDto>>.Success(
            result.Value!,
            "Chart of accounts retrieved successfully."));
    }

    [HttpGet("accounts/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ChartOfAccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ChartOfAccountDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAccountById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetChartOfAccountByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(ApiResponse<ChartOfAccountDto>.NotFound(
                result.ErrorDescription!));
        }

        return Ok(ApiResponse<ChartOfAccountDto>.Success(
            result.Value!,
            "Account retrieved successfully."));
    }

    [HttpPost("accounts")]
    [Authorize(Policy = "FinanceWrite")]
    [ProducesResponseType(typeof(ApiResponse<ChartOfAccountDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ChartOfAccountDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAccount(
        [FromBody] CreateChartOfAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateChartOfAccountCommand
        {
            AccountCode = request.AccountCode,
            AccountName = request.AccountName,
            AccountType = request.AccountType,
            ParentAccountId = request.ParentAccountId,
            Description = request.Description
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<ChartOfAccountDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return CreatedAtAction(
            nameof(GetAccountById),
            new { id = result.Value!.Id },
            ApiResponse<ChartOfAccountDto>.Success(
                result.Value,
                "Account created successfully.",
                201));
    }

    [HttpPut("accounts/{id:guid}")]
    [Authorize(Policy = "FinanceWrite")]
    [ProducesResponseType(typeof(ApiResponse<ChartOfAccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ChartOfAccountDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ChartOfAccountDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAccount(
        Guid id,
        [FromBody] UpdateChartOfAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateChartOfAccountCommand
        {
            Id = id,
            AccountName = request.AccountName,
            AccountType = request.AccountType,
            ParentAccountId = request.ParentAccountId,
            Description = request.Description,
            IsActive = request.IsActive
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.ErrorCode == "UpdateChartOfAccount.NotFound")
            {
                return NotFound(ApiResponse<ChartOfAccountDto>.NotFound(
                    result.ErrorDescription!));
            }

            return BadRequest(ApiResponse<ChartOfAccountDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<ChartOfAccountDto>.Success(
            result.Value!,
            "Account updated successfully."));
    }
    [HttpPost("journal-entries")]
    [Authorize(Policy = "FinanceWrite")]
    [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateJournalEntry(
        [FromBody] CreateJournalEntryRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateJournalEntryCommand
        {
            Description = request.Description,
            EntryDate = request.EntryDate,
            Lines = request.Lines.Select(l => new CreateJournalEntryLineDto
            {
                AccountId = l.AccountId,
                Debit = l.Debit,
                Credit = l.Credit,
                Description = l.Description
            }).ToList()
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<JournalEntryDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return CreatedAtAction(
            nameof(GetJournalEntryById),
            new { id = result.Value!.Id },
            ApiResponse<JournalEntryDto>.Success(
                result.Value,
                "Journal entry created successfully.",
                201));
    }
    [HttpPost("journal-entries/{id:guid}/post")]
    [Authorize(Policy = "FinanceWrite")]
    [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PostJournalEntry(
        Guid id,
        [FromBody] PostJournalEntryRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new PostJournalEntryCommand
        {
            JournalEntryId = id,
            PostedBy = request.PostedBy
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.ErrorCode == "PostJournalEntry.NotFound")
            {
                return NotFound(ApiResponse<JournalEntryDto>.NotFound(
                    result.ErrorDescription!));
            }

            return BadRequest(ApiResponse<JournalEntryDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<JournalEntryDto>.Success(
            result.Value!,
            "Journal entry posted successfully."));
    }

    [HttpGet("journal-entries/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetJournalEntryById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetJournalEntryByIdQuery { Id = id };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(ApiResponse<JournalEntryDto>.NotFound(
                result.ErrorDescription!));
        }

        return Ok(ApiResponse<JournalEntryDto>.Success(
            result.Value!,
            "Journal entry retrieved successfully."));
    }
    [HttpGet("reports/summary")]
    [Authorize(Policy = "FinanceWrite")]
    [ProducesResponseType(typeof(ApiResponse<FinancialSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<FinancialSummaryDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetFinancialSummary(
        [FromQuery] DateTime periodStart,
        [FromQuery] DateTime periodEnd,
        CancellationToken cancellationToken = default)
    {
        var query = new GetFinancialSummaryQuery
        {
            PeriodStart = periodStart,
            PeriodEnd = periodEnd
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<FinancialSummaryDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<FinancialSummaryDto>.Success(
            result.Value!,
            "Financial summary retrieved successfully."));
    }
}
public class PostJournalEntryRequest
{
public Guid PostedBy { get; set; }
}