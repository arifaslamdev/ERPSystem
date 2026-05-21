using ERP.Application.DTOs.Auth;
using FluentValidation;

namespace ERP.Application.Validators.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Please enter your email")
            .EmailAddress().WithMessage("That doesn't look like a valid email");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Please enter your password");
    }
}