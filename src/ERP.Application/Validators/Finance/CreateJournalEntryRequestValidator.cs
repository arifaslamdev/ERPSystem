using ERP.Application.DTOs.Finance;
using FluentValidation;

namespace ERP.Application.Validators.Finance;

public class CreateJournalEntryRequestValidator : AbstractValidator<CreateJournalEntryRequest>
{
    public CreateJournalEntryRequestValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Please provide a description")
            .MaximumLength(500);

        RuleFor(x => x.EntryDate)
            .NotEmpty().WithMessage("Entry date is required")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Entry date cannot be in the future");

        RuleFor(x => x.Lines)
            .NotEmpty().WithMessage("At least one line is required")
            .Must(l => l.Count >= 2).WithMessage("Journal entries require at least 2 lines");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.AccountId).NotEmpty().WithMessage("Please select an account");
            line.RuleFor(l => l.Debit).GreaterThanOrEqualTo(0);
            line.RuleFor(l => l.Credit).GreaterThanOrEqualTo(0);
            line.RuleFor(l => l)
                .Must(l => (l.Debit > 0 && l.Credit == 0) || (l.Credit > 0 && l.Debit == 0))
                .WithMessage("Each line must be either debit or credit, not both");
            line.RuleFor(l => l.Description).MaximumLength(300).When(l => l.Description is not null);
        });

        RuleFor(x => x.Lines)
            .Must(lines =>
            {
                var debits = lines.Sum(l => l.Debit);
                var credits = lines.Sum(l => l.Credit);
                return Math.Abs(debits - credits) < 0.01m;
            })
            .WithMessage("Debits must equal credits - journal entry must balance")
            .When(x => x.Lines is { Count: >= 2 });

        RuleFor(x => x.Lines)
            .Must(l => l.Any(x => x.Debit > 0)).WithMessage("At least one debit line required")
            .When(x => x.Lines is { Count: >= 2 });

        RuleFor(x => x.Lines)
            .Must(l => l.Any(x => x.Credit > 0)).WithMessage("At least one credit line required")
            .When(x => x.Lines is { Count: >= 2 });
    }
}