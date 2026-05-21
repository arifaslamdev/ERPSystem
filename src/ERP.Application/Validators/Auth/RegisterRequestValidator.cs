using ERP.Application.DTOs.Auth;
using FluentValidation;

namespace ERP.Application.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email required")
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Please enter a password")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches("[A-Z]").WithMessage("Include at least one capital letter")
            .Matches("[a-z]").WithMessage("Include at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Include at least one number")
            .Matches("[^a-zA-Z0-9]").WithMessage("Include at least one special character (!@#$%)");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Please confirm your password")
            .Equal(x => x.Password).WithMessage("Passwords don't match");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100);

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Please select a role")
            .Must(r => r is "Admin" or "Manager" or "Accountant" or "Employee")
            .WithMessage("Invalid role selected");
    }
}