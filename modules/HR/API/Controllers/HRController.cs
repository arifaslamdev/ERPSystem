using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Common;
using ERP.Domain.Enums;
using HR.Application.Commands.CreateDepartment;
using HR.Application.Commands.CreateEmployee;
using HR.Application.Commands.ProcessPayroll;
using HR.Application.Commands.UpdateDepartment;
using HR.Application.Commands.UpdateEmployee;
using HR.Application.Queries.GetDepartmentById;
using HR.Application.Queries.GetDepartments;
using HR.Application.Queries.GetEmployeeById;
using HR.Application.Queries.GetEmployees;
using HR.Application.Queries.GetPayrollsByEmployee;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Authorize(Policy = "HRRead")]
public class HRController : ControllerBase
{
    private readonly IMediator _mediator;

    public HRController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("employees")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetEmployees(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? departmentId = null,
        [FromQuery] EmployeeStatus? status = null,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetEmployeesQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            DepartmentId = departmentId,
            Status = status,
            SearchTerm = searchTerm
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<PagedResult<EmployeeDto>>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<PagedResult<EmployeeDto>>.Success(
            result.Value!,
            "Employees retrieved successfully."));
    }

    [HttpGet("employees/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeeById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetEmployeeByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(ApiResponse<EmployeeDto>.NotFound(
                result.ErrorDescription!));
        }

        return Ok(ApiResponse<EmployeeDto>.Success(
            result.Value!,
            "Employee retrieved successfully."));
    }

    [HttpPost("employees")]
    [Authorize(Policy = "HRWrite")]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEmployee(
        [FromBody] ERP.Application.DTOs.HR.CreateEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateEmployeeCommand
        {
            EmployeeCode = request.EmployeeCode,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            DepartmentId = request.DepartmentId,
            Position = request.Position,
            HireDate = request.HireDate,
            BaseSalary = request.BaseSalary,
            Currency = request.Currency,
            AddressStreet = request.Address.Street,
            AddressCity = request.Address.City,
            AddressState = request.Address.State,
            AddressCountry = request.Address.Country,
            AddressZipCode = request.Address.ZipCode
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<EmployeeDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return CreatedAtAction(
            nameof(GetEmployeeById),
            new { id = result.Value!.Id },
            ApiResponse<EmployeeDto>.Success(
                result.Value,
                "Employee created successfully.",
                201));
    }

    [HttpPut("employees/{id:guid}")]
    [Authorize(Policy = "HRWrite")]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEmployee(
        Guid id,
        [FromBody] ERP.Application.DTOs.HR.UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateEmployeeCommand
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            DepartmentId = request.DepartmentId,
            Position = request.Position,
            Status = request.Status,
            BaseSalary = request.BaseSalary,
            Currency = request.Currency,
            AddressStreet = request.Address.Street,
            AddressCity = request.Address.City,
            AddressState = request.Address.State,
            AddressCountry = request.Address.Country,
            AddressZipCode = request.Address.ZipCode
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.ErrorCode == "Employee.NotFound")
            {
                return NotFound(ApiResponse<EmployeeDto>.NotFound(
                    result.ErrorDescription!));
            }

            return BadRequest(ApiResponse<EmployeeDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<EmployeeDto>.Success(
            result.Value!,
            "Employee updated successfully."));
    }

    [HttpGet("departments")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<DepartmentDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<DepartmentDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDepartments(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetDepartmentsQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            SearchTerm = searchTerm
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<PagedResult<DepartmentDto>>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<PagedResult<DepartmentDto>>.Success(
            result.Value!,
            "Departments retrieved successfully."));
    }

    [HttpGet("departments/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDepartmentById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetDepartmentByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(ApiResponse<DepartmentDto>.NotFound(
                result.ErrorDescription!));
        }

        return Ok(ApiResponse<DepartmentDto>.Success(
            result.Value!,
            "Department retrieved successfully."));
    }
[HttpPost("departments")]
    [Authorize(Policy = "HRWrite")]
    [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDepartment(
        [FromBody] ERP.Application.DTOs.HR.CreateDepartmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateDepartmentCommand
        {
            Name = request.Name,
            Description = request.Description,
            ManagerId = request.ManagerId
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<DepartmentDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return CreatedAtAction(
            nameof(GetDepartmentById),
            new { id = result.Value!.Id },
            ApiResponse<DepartmentDto>.Success(
                result.Value,
                "Department created successfully.",
                201));
    }
[HttpPut("departments/{id:guid}")]
    [Authorize(Policy = "HRWrite")]
    [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDepartment(
        Guid id,
        [FromBody] ERP.Application.DTOs.HR.UpdateDepartmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateDepartmentCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            ManagerId = request.ManagerId
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.ErrorCode == "Department.NotFound")
            {
                return NotFound(ApiResponse<DepartmentDto>.NotFound(
                    result.ErrorDescription!));
            }

            return BadRequest(ApiResponse<DepartmentDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<DepartmentDto>.Success(
            result.Value!,
            "Department updated successfully."));
    }
[HttpPost("payroll/process")]
    [Authorize(Policy = "HRWrite")]
    [ProducesResponseType(typeof(ApiResponse<PayrollDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<PayrollDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ProcessPayroll(
        [FromBody] ERP.Application.DTOs.HR.ProcessPayrollRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new ProcessPayrollCommand
        {
            EmployeeId = request.EmployeeId,
            PeriodStart = request.PeriodStart,
            PeriodEnd = request.PeriodEnd,
            Allowances = request.Allowances,
            Deductions = request.Deductions,
            Currency = request.Currency,
            Notes = request.Notes,
            ProcessedBy = request.ProcessedBy
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<PayrollDto>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<PayrollDto>.Success(
            result.Value!,
            "Payroll processed successfully."));
    }
[HttpGet("payroll/employee/{employeeId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PayrollDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PayrollDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPayrollsByEmployee(
        Guid employeeId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPayrollsByEmployeeQuery
        {
            EmployeeId = employeeId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(ApiResponse<PagedResult<PayrollDto>>.Fail(
                result.ErrorDescription!,
                [result.ErrorCode!],
                400));
        }

        return Ok(ApiResponse<PagedResult<PayrollDto>>.Success(
            result.Value!,
            "Payroll records retrieved successfully."));
    }
}