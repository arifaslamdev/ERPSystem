using ERP.Domain.Enums;
using FluentValidation;

namespace Inventory.Application.Validators;

// Simple validation for now - can add cross-field rules if needed
// Example: check UnitPrice matches category price range
public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.ProductCode)
            .NotEmpty().WithMessage("Please provide a product code")
            .MaximumLength(20).WithMessage("Product code cannot exceed 20 characters");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required")
            .MaximumLength(200);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Please select a valid category");

        RuleFor(x => x.UnitOfMeasure)
            .NotEmpty().WithMessage("Unit of measure is required")
            .MaximumLength(50);

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("Price must be greater than zero")
            .LessThan(1000000m).WithMessage("Price exceeds maximum allowed");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Reorder level cannot be negative");
    }
}

public class CreateProductRequest
{
    public string ProductCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProductCategory Category { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public decimal ReorderLevel { get; set; }
}
