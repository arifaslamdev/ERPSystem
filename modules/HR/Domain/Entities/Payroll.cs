using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Events;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;

namespace HR.Domain.Entities;

// Payroll run for an employee in a specific period
public class Payroll : BaseEntity, IAggregateRoot
{
    public Guid EmployeeId { get; private set; }
    public Employee? Employee { get; private set; }
    public Period Period { get; private set; }
    public Money BaseSalary { get; private set; }
    public Money Allowances { get; private set; }
    public Money Deductions { get; private set; }
    public Money GrossSalary { get; private set; }
    public Money NetSalary { get; private set; }
    public PayrollStatus Status { get; private set; }
    public DateTime? ProcessedDate { get; private set; }
    public Guid? ProcessedBy { get; private set; }
    public string? Notes { get; private set; }

    private Payroll() : base()
    {
        Period = new Period(DateTime.MinValue, DateTime.MinValue);
        BaseSalary = Money.Zero("USD");
        Allowances = Money.Zero("USD");
        Deductions = Money.Zero("USD");
        GrossSalary = Money.Zero("USD");
        NetSalary = Money.Zero("USD");
    }

    public Payroll(
        Guid employeeId,
        Period period,
        Money baseSalary,
        Money? allowances = null,
        Money? deductions = null,
        string? notes = null) : base()
    {
        if (employeeId == Guid.Empty)
            throw new ArgumentException("Employee ID cannot be empty.", nameof(employeeId));

        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(baseSalary);

        if (baseSalary.Amount <= 0)
            throw new BusinessRuleViolationException(
                "Payroll.BaseSalaryMustBePositive",
                "Base salary must be greater than zero.");

        EmployeeId = employeeId;
        Period = period;
        BaseSalary = baseSalary;
        Allowances = allowances ?? Money.Zero(baseSalary.Currency);
        Deductions = deductions ?? Money.Zero(baseSalary.Currency);
        Notes = notes;
        Status = PayrollStatus.Pending;

        Recalculate();
    }

    public void Process(Guid processedBy)
    {
        if (processedBy == Guid.Empty)
            throw new ArgumentException("Processed by user ID cannot be empty.", nameof(processedBy));

        if (Status == PayrollStatus.Processed)
            throw new BusinessRuleViolationException(
                "Payroll.AlreadyProcessed",
                "Payroll has already been processed.");

        if (Status == PayrollStatus.Cancelled)
            throw new BusinessRuleViolationException(
                "Payroll.AlreadyCancelled",
                "Cannot process a cancelled payroll.");

        if (Status == PayrollStatus.Paid)
            throw new BusinessRuleViolationException(
                "Payroll.AlreadyPaid",
                "Payroll has already been paid.");

        Status = PayrollStatus.Processed;
        ProcessedDate = DateTime.UtcNow;
        ProcessedBy = processedBy;
        MarkAsUpdated();

        AddDomainEvent(new PayrollProcessedEvent(
            Id,
            Period.ToString(),
            GrossSalary.Amount,
            NetSalary.Amount,
            Deductions.Amount,
            1,
            processedBy.ToString()));
    }

    public void Cancel(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason cannot be null or empty.", nameof(reason));

        if (Status == PayrollStatus.Cancelled)
            throw new BusinessRuleViolationException(
                "Payroll.AlreadyCancelled",
                "Payroll is already cancelled.");

        if (Status == PayrollStatus.Paid)
            throw new BusinessRuleViolationException(
                "Payroll.CannotCancelPaidPayroll",
                "Cannot cancel a payroll that has already been paid.");

        Status = PayrollStatus.Cancelled;
        Notes = string.IsNullOrWhiteSpace(Notes)
            ? $"Cancelled: {reason}"
            : $"{Notes} | Cancelled: {reason}";
        MarkAsUpdated();
    }

    public void AddAllowance(Money allowance)
    {
        ArgumentNullException.ThrowIfNull(allowance);

        if (Status != PayrollStatus.Pending)
            throw new BusinessRuleViolationException(
                "Payroll.CanOnlyModifyPendingPayroll",
                "Allowances can only be added to a pending payroll.");

        Allowances = Allowances + allowance;
        Recalculate();
        MarkAsUpdated();
    }

    public void AddDeduction(Money deduction)
    {
        ArgumentNullException.ThrowIfNull(deduction);

        if (Status != PayrollStatus.Pending)
            throw new BusinessRuleViolationException(
                "Payroll.CanOnlyModifyPendingPayroll",
                "Deductions can only be added to a pending payroll.");

        Deductions = Deductions + deduction;
        Recalculate();
        MarkAsUpdated();
    }

    public void Recalculate()
    {
        // Performance: Skip if amounts haven't changed - add dirty flag
        GrossSalary = BaseSalary + Allowances;
        NetSalary = GrossSalary - Deductions;
    }

    // WIP: MarkAsPaid method needed - will implement after payment integration
    // public void MarkAsPaid(Guid paymentReference) { ... }
}