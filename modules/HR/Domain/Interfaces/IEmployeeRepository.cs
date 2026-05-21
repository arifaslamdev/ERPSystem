using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Interfaces;
using HR.Domain.Entities;

namespace HR.Domain.Interfaces;

// Consider: Merge with base IRepository if only these methods are ever needed
// Current separation allows for testing but adds indirection
public interface IEmployeeRepository : IRepository<Employee>
{
    // Query methods
    Task<Employee?> GetByCodeAsync(string employeeCode, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> GetByDepartmentAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> GetByStatusAsync(EmployeeStatus status, CancellationToken cancellationToken = default);

    // Existence checks - could be optimized with filtered indexes
    Task<bool> CodeExistsAsync(string employeeCode, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
