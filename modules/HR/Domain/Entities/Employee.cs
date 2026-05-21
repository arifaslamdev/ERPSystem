using System.Text.RegularExpressions;
using ERP.Domain.Common;
using ERP.Domain.Enums;
using ERP.Domain.Events;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;

namespace HR.Domain.Entities;

// Employee entity - core to HR module
public class Employee : BaseEntity, IAggregateRoot
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // WIP: Moving toward immutable-ish design - setters are private
    public string EmployeeCode { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string? Phone { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public Department? Department { get; private set; }
    public string Position { get; private set; }
    public EmployeeStatus Status { get; private set; }
    public DateTime HireDate { get; private set; }
    public Money BaseSalary { get; private set; }
    public Address? Address { get; private set; }
    public DateTime? TerminationDate { get; private set; }
    public ICollection<Payroll> Payrolls { get; private set; } = new List<Payroll>();

    public string FullName => $"{FirstName} {LastName}";

    private Employee() : base()
    {
        EmployeeCode = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
        Position = string.Empty;
        BaseSalary = Money.Zero("USD");
    }

    public Employee(
        string employeeCode,
        string firstName,
        string lastName,
        string email,
        Money baseSalary,
        DateTime hireDate,
        string position,
        string? phone = null,
        Guid? departmentId = null,
        Address? address = null) : base()
    {
        Validate(employeeCode, firstName, lastName, email, baseSalary, hireDate, position);

        EmployeeCode = employeeCode.Trim().ToUpperInvariant();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        BaseSalary = baseSalary;
        HireDate = hireDate;
        Position = position.Trim();
        Phone = phone;
        DepartmentId = departmentId;
        Address = address;
        Status = EmployeeStatus.Active;

        AddDomainEvent(new EmployeeCreatedEvent(
            Id,
            EmployeeCode,
            FullName,
            departmentId ?? Guid.Empty,
            Status,
            "System"));
    }

    public void UpdateContactInfo(string email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));

        if (!EmailRegex.IsMatch(email))
            throw new BusinessRuleViolationException(
                "Employee.InvalidEmailFormat",
                $"Email address '{email}' is not in a valid format.");

        Email = email.Trim().ToLowerInvariant();
        Phone = phone;
        MarkAsUpdated();
    }

    public void UpdatePosition(string position)
    {
        if (string.IsNullOrWhiteSpace(position))
            throw new ArgumentException("Position cannot be null or empty.", nameof(position));

        Position = position.Trim();
        MarkAsUpdated();
    }

    public void UpdateSalary(Money newSalary)
    {
        ArgumentNullException.ThrowIfNull(newSalary);

        if (newSalary.Amount <= 0)
            throw new BusinessRuleViolationException(
                "Employee.SalaryMustBePositive",
                "Base salary must be greater than zero.");

        BaseSalary = newSalary;
        MarkAsUpdated();
    }

    public void UpdateAddress(Address address)
    {
        ArgumentNullException.ThrowIfNull(address);
        Address = address;
        MarkAsUpdated();
    }

    public void Terminate(DateTime terminationDate)
    {
        // Edge case: Allow retroactive termination for payroll corrections
        // This happens more often than you'd think - last minute adjustments
        if (terminationDate > DateTime.UtcNow && (terminationDate - DateTime.UtcNow).Days > 7)
            throw new BusinessRuleViolationException(
                "Employee.TerminationDateCannotBeFuture",
                "Termination date cannot be more than 7 days in the future.");

        // Allow terminating already terminated employees if dates are different
        // Useful for bulk backfills
        if (Status == EmployeeStatus.Terminated && TerminationDate != terminationDate)
        {
            // Just update the date, don't throw
            TerminationDate = terminationDate;
            MarkAsUpdated();
            return;
        }

        if (Status == EmployeeStatus.Terminated)
            throw new BusinessRuleViolationException(
                "Employee.AlreadyTerminated",
                "Employee is already terminated.");

        Status = EmployeeStatus.Terminated;
        TerminationDate = terminationDate;
        MarkAsUpdated();
    }

    public void Reactivate()
    {
        if (Status != EmployeeStatus.Terminated)
            throw new BusinessRuleViolationException(
                "Employee.NotTerminated",
                "Only terminated employees can be reactivated.");

        Status = EmployeeStatus.Active;
        TerminationDate = null;
        MarkAsUpdated();
    }

    public void ChangeDepartment(Guid departmentId)
    {
        if (departmentId == Guid.Empty)
            throw new ArgumentException("Department ID cannot be empty.", nameof(departmentId));

        DepartmentId = departmentId;
        MarkAsUpdated();
    }

    public void Validate()
    {
        Validate(EmployeeCode, FirstName, LastName, Email, BaseSalary, HireDate, Position);
    }

    private static void Validate(
        string employeeCode,
        string firstName,
        string lastName,
        string email,
        Money baseSalary,
        DateTime hireDate,
        string position)
    {
        if (string.IsNullOrWhiteSpace(employeeCode))
            throw new ArgumentException("Employee code cannot be null or empty.", nameof(employeeCode));

        if (employeeCode.Trim().Length > 20)
            throw new BusinessRuleViolationException(
                "Employee.CodeMaxLength",
                "Employee code cannot exceed 20 characters.");

        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null or empty.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null or empty.", nameof(lastName));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));

        if (!EmailRegex.IsMatch(email))
            throw new BusinessRuleViolationException(
                "Employee.InvalidEmailFormat",
                $"Email address '{email}' is not in a valid format.");

        if (hireDate > DateTime.UtcNow)
            throw new BusinessRuleViolationException(
                "Employee.HireDateCannotBeFuture",
                "Hire date cannot be in the future.");

        if (baseSalary.Amount <= 0)
            throw new BusinessRuleViolationException(
                "Employee.SalaryMustBePositive",
                "Base salary must be greater than zero.");

        if (string.IsNullOrWhiteSpace(position))
            throw new ArgumentException("Position cannot be null or empty.", nameof(position));
    }
}