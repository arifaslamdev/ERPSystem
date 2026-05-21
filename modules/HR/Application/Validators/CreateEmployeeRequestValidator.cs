using FluentValidation;

namespace HR.Application.Validators;

// Complex validation - could be simplified with custom validators
// Currently using inline rules for clarity but should extract for reusability
public class CreateEmployeeRequestValidator : AbstractValidator<HR.Application.Commands.CreateEmployee.CreateEmployeeCommand>
{
public CreateEmployeeRequestValidator()
    {
        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("Employee code is required.")
            .MaximumLength(20).WithMessage("Employee code cannot exceed 20 characters.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(256).WithMessage("Email cannot exceed 256 characters.");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("Position is required.")
            .MaximumLength(200).WithMessage("Position cannot exceed 200 characters.");

        RuleFor(x => x.BaseSalary)
            .GreaterThan(0).WithMessage("Base salary must be greater than zero.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required.")
            .Length(3).WithMessage("Currency must be a 3-letter ISO 4217 code.");

        RuleFor(x => x.HireDate)
            .NotEmpty().WithMessage("Hire date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Hire date cannot be in the future.");

        RuleFor(x => x.Phone)
            .MaximumLength(50).WithMessage("Phone number cannot exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.DepartmentId)
            .NotEqual(Guid.Empty).WithMessage("Department ID cannot be an empty GUID.")
            .When(x => x.DepartmentId.HasValue);

        // Address validation: if any address field is provided, all fields are required
        When(x => !string.IsNullOrWhiteSpace(x.AddressStreet) ||
                   !string.IsNullOrWhiteSpace(x.AddressCity) ||
                   !string.IsNullOrWhiteSpace(x.AddressState) ||
                   !string.IsNullOrWhiteSpace(x.AddressCountry) ||
                   !string.IsNullOrWhiteSpace(x.AddressZipCode), () =>
        {
            RuleFor(x => x.AddressStreet)
                .NotEmpty().WithMessage("Street is required when providing an address.")
                .MaximumLength(300).WithMessage("Street cannot exceed 300 characters.");

            RuleFor(x => x.AddressCity)
                .NotEmpty().WithMessage("City is required when providing an address.")
                .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

            RuleFor(x => x.AddressState)
                .NotEmpty().WithMessage("State is required when providing an address.")
                .MaximumLength(100).WithMessage("State cannot exceed 100 characters.");

            RuleFor(x => x.AddressCountry)
                .NotEmpty().WithMessage("Country is required when providing an address.")
                .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");

            RuleFor(x => x.AddressZipCode)
                .NotEmpty().WithMessage("ZIP code is required when providing an address.")
                .MaximumLength(20).WithMessage("ZIP code cannot exceed 20 characters.");
        });
    }
}
