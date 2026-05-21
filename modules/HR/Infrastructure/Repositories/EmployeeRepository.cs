using System.Linq.Expressions;
using ERP.Domain.Enums;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Repositories;
public class EmployeeRepository : IEmployeeRepository
{
    private readonly DbContext _dbContext;
    private readonly DbSet<Employee> _dbSet;
    public EmployeeRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = dbContext.Set<Employee>();
    }
public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.Department)
            .Include(e => e.Payrolls)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }
public async Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.Department)
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToListAsync(cancellationToken);
    }
public async Task AddAsync(Employee entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity, cancellationToken);
    }
public Task UpdateAsync(Employee entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbContext.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }
public Task DeleteAsync(Employee entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
    }
public async Task<bool> AnyAsync(Expression<Func<Employee, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
public async Task<int> CountAsync(Expression<Func<Employee, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate is null
            ? await _dbSet.CountAsync(cancellationToken)
            : await _dbSet.CountAsync(predicate, cancellationToken);
    }
public async Task<Employee?> GetByCodeAsync(string employeeCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(employeeCode))
            throw new ArgumentException("Employee code cannot be null or empty.", nameof(employeeCode));

        return await _dbSet
            .Include(e => e.Department)
            .Include(e => e.Payrolls)
            .FirstOrDefaultAsync(
                e => e.EmployeeCode == employeeCode.Trim().ToUpperInvariant(),
                cancellationToken);
    }
public async Task<IReadOnlyList<Employee>> GetByDepartmentAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.Department)
            .Where(e => e.DepartmentId == departmentId)
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToListAsync(cancellationToken);
    }
public async Task<IReadOnlyList<Employee>> GetByStatusAsync(EmployeeStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.Department)
            .Where(e => e.Status == status)
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToListAsync(cancellationToken);
    }
public async Task<bool> CodeExistsAsync(string employeeCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(employeeCode))
            return false;

        return await _dbSet.AnyAsync(
            e => e.EmployeeCode == employeeCode.Trim().ToUpperInvariant(),
            cancellationToken);
    }
public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var normalizedEmail = email.Trim().ToLowerInvariant();

        return excludeId.HasValue
            ? await _dbSet.AnyAsync(
                e => e.Email == normalizedEmail && e.Id != excludeId.Value,
                cancellationToken)
            : await _dbSet.AnyAsync(
                e => e.Email == normalizedEmail,
                cancellationToken);
    }
}