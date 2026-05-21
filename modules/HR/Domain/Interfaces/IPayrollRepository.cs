using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Interfaces;
using HR.Domain.Entities;

namespace HR.Domain.Interfaces;
public interface IPayrollRepository : IRepository<Payroll>
{
    Task<IReadOnlyList<Payroll>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payroll>> GetByPeriodAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payroll>> GetByStatusAsync(PayrollStatus status, CancellationToken cancellationToken = default);
    Task<bool> ExistsForEmployeeInPeriodAsync(Guid employeeId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
