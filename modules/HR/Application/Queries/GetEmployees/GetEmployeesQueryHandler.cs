using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.Interfaces;
using ERP.Domain.Common;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Queries.GetEmployees;

public class GetEmployeesQueryHandler
    : IRequestHandler<GetEmployeesQuery, Result<PagedResult<EmployeeDto>>>
{
    private readonly IEmployeeRepository _empRepo;
    private readonly ICacheService _cache;

    public GetEmployeesQueryHandler(IEmployeeRepository empRepo, ICacheService cache)
    {
        _empRepo = empRepo;
        _cache = cache;
    }

    public async Task<Result<PagedResult<EmployeeDto>>> Handle(
        GetEmployeesQuery request,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var cacheKey = $"emp:p{request.PageNumber}:s{request.PageSize}:d{request.DepartmentId}:st{request.Status}:{request.SearchTerm}";

        if (await _cache.GetAsync<PagedResult<EmployeeDto>>(cacheKey, ct) is { } cached)
            return Result<PagedResult<EmployeeDto>>.Success(cached);

        var employees = await _empRepo.GetAllAsync(ct);
        var query = employees.AsQueryable();

        if (request.DepartmentId.HasValue)
            query = query.Where(e => e.DepartmentId == request.DepartmentId.Value);

        if (request.Status.HasValue)
            query = query.Where(e => e.Status == request.Status.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLowerInvariant();
            query = query.Where(e =>
                e.EmployeeCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                e.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                e.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                e.Email.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var total = query.Count();
        var page = Math.Max(request.PageNumber, 1);
        var size = Math.Clamp(request.PageSize, 1, 100);

        var items = query
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(MapToDto)
            .ToList();

        var result = new PagedResult<EmployeeDto>(items, total, page, size);

        await _cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), ct);
        return Result<PagedResult<EmployeeDto>>.Success(result);
    }

    private static EmployeeDto MapToDto(Employee e) => new()
    {
        Id = e.Id,
        EmployeeCode = e.EmployeeCode,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        Phone = e.Phone,
        DepartmentId = e.DepartmentId,
        DepartmentName = e.Department?.Name,
        Position = e.Position,
        Status = e.Status,
        HireDate = e.HireDate,
        BaseSalary = e.BaseSalary.Amount
    };
}