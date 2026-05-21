using ERP.Domain.Common;
using ERP.Domain.Interfaces;
using HR.Domain.Entities;

namespace HR.Domain.Interfaces;
public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
