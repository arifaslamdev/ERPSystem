using System.Linq.Expressions;
using ERP.Domain.Enums;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Repositories;
public class PayrollRepository : IPayrollRepository
{
    private readonly DbContext _dbContext;
    private readonly DbSet<Payroll> _dbSet;
    public PayrollRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = dbContext.Set<Payroll>();
    }
public async Task<Payroll?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Employee)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<Payroll>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Employee)
            .OrderByDescending(p => p.Period.StartDate)
            .ThenBy(p => p.EmployeeId)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(Payroll entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(Payroll entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbContext.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }
public Task DeleteAsync(Payroll entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(p => p.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<Payroll, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<Payroll, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _dbSet.CountAsync(cancellationToken)
            : await _dbSet.CountAsync(predicate, cancellationToken);
    }
public async Task<IReadOnlyList<Payroll>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Employee)
            .Where(p => p.EmployeeId == employeeId)
            .OrderByDescending(p => p.Period.StartDate)
            .ToListAsync(cancellationToken);
    }
public async Task<IReadOnlyList<Payroll>> GetByPeriodAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Employee)
            .Where(p => p.Period.StartDate >= startDate && p.Period.EndDate <= endDate)
            .OrderByDescending(p => p.Period.StartDate)
            .ThenBy(p => p.EmployeeId)
            .ToListAsync(cancellationToken);
    }
public async Task<IReadOnlyList<Payroll>> GetByStatusAsync(PayrollStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Employee)
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.Period.StartDate)
            .ThenBy(p => p.EmployeeId)
            .ToListAsync(cancellationToken);
    }
public async Task<bool> ExistsForEmployeeInPeriodAsync(
        Guid employeeId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            p => p.EmployeeId == employeeId &&
                 p.Period.StartDate <= endDate &&
                 p.Period.EndDate >= startDate,
            cancellationToken);
    }
}