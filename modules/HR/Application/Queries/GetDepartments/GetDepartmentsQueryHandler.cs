using ERP.Application.Common;
using ERP.Application.DTOs.HR;
using ERP.Domain.Common;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using MediatR;

namespace HR.Application.Queries.GetDepartments;
public class GetDepartmentsQueryHandler
    : IRequestHandler<GetDepartmentsQuery, Result<PagedResult<DepartmentDto>>>
{
    private readonly IDepartmentRepository _departmentRepository;
    public GetDepartmentsQueryHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }
public async Task<Result<PagedResult<DepartmentDto>>> Handle(
        GetDepartmentsQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Get all departments (with includes)
        var allDepartments = await _departmentRepository.GetAllAsync(cancellationToken);

        // Apply filters
        var filtered = allDepartments.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.Trim().ToLowerInvariant();
            filtered = filtered.Where(d =>
                d.Name.ToLowerInvariant().Contains(searchTerm) ||
                (d.Description != null && d.Description.ToLowerInvariant().Contains(searchTerm)));
        }

        // Get total count after filtering
        var totalCount = filtered.Count();

        // Apply pagination
        var pagedItems = filtered
            .OrderBy(d => d.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        // Map to DTOs
        var dtos = pagedItems.Select(MapToDto).ToList();

        var result = new PagedResult<DepartmentDto>(
            dtos,
            totalCount,
            request.PageNumber,
            request.PageSize);

        return Result<PagedResult<DepartmentDto>>.Success(result);
    }
private static DepartmentDto MapToDto(Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Description = department.Description,
        ManagerId = department.ManagerId,
        ManagerName = department.Manager?.FullName,
        EmployeeCount = department.EmployeeCount
    };
}
