using ERP.Application.DTOs.Finance;
using ERP.Domain.Enums;
using FluentValidation;

namespace ERP.Application.Validators.Finance;

public class CreateChartOfAccountRequestValidator
    : AbstractValidator<CreateChartOfAccountRequest>
{
    public CreateChartOfAccountRequestValidator()
    {
        RuleFor(x => x.AccountCode)
            .NotEmpty().WithMessage("Account code is required")
            .MaximumLength(20).WithMessage("Max 20 characters")
            .Matches(@"^\d+$").WithMessage("Numbers only");

        RuleFor(x => x.AccountName)
            .NotEmpty().WithMessage("Account name is required")
            .MaximumLength(200);

        RuleFor(x => x.AccountType)
            .IsInEnum()
            .WithMessage($"Valid types: {string.Join(", ", Enum.GetNames<AccountType>())}");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => x.Description is not null);
    }
}