using ERP.Domain.Entities;

namespace ERP.Domain.Interfaces;

public interface IAuditLogRepository : IRepository<AuditLog>
{
    Task<IReadOnlyList<AuditLog>> GetByUserIdAsync(Guid userId, int count = 50, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> GetByEntityAsync(string entityName, string entityId, int count = 50, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> GetByDateRangeAsync(DateTime from, DateTime to, int count = 100, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> GetFailedLoginAttemptsAsync(string email, int count = 10, CancellationToken cancellationToken = default);
}