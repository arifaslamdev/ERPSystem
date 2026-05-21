using ERP.Application.DTOs.HR;
using FluentValidation;

namespace ERP.Application.Validators.HR;

public class CreateEmployeeRequestValidator : AbstractValidator<CreateEmployeeRequest>
{
    public CreateEmployeeRequestValidator()
    {
        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("Employee code is required")
            .MaximumLength(20);

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Please provide a valid email");

        RuleFor(x => x.Phone)
            .Matches(@"^[\d\s\+\-\(\)]+$").WithMessage("Invalid phone format")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("Position is required")
            .MaximumLength(200);

        RuleFor(x => x.HireDate)
            .NotEmpty().WithMessage("Please provide hire date")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Hire date cannot be in the future");

        RuleFor(x => x.BaseSalary)
            .GreaterThan(500m).WithMessage("Salary must meet minimum wage requirement")
            .LessThan(500000m).WithMessage("Salary exceeds company policy limit");

        RuleFor(x => x.Address)
            .NotNull().WithMessage("Address is required")
            .SetValidator(new AddressDtoValidator());
    }
}

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.Street).NotEmpty().WithMessage("Street address is required").MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().WithMessage("City is required").MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().WithMessage("State is required").MaximumLength(100);
        RuleFor(x => x.Country).NotEmpty().WithMessage("Country is required").MaximumLength(100);
        RuleFor(x => x.ZipCode).NotEmpty().WithMessage("Zip code is required").MaximumLength(20);
    }
}