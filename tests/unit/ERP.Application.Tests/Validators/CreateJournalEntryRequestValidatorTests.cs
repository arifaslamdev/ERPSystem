using FluentAssertions;
using ERP.Application.DTOs.Finance;
using ERP.Application.Validators.Finance;
using Xunit;

namespace ERP.Application.Tests.Validators;

/// <summary>
/// Unit tests for CreateJournalEntryRequestValidator.
/// Validates double-entry bookkeeping rules:
///   - Minimum 2 lines per entry
///   - Total debits must equal total credits (balanced entry)
///   - Each line must have either a debit or credit (not both zero, not both non-zero)
/// </summary>
public class CreateJournalEntryRequestValidatorTests
{
    private readonly CreateJournalEntryRequestValidator _validator;

    public CreateJournalEntryRequestValidatorTests()
    {
        _validator = new CreateJournalEntryRequestValidator();
    }

    /// <summary>
    /// Creates a valid balanced journal entry request with 2 lines.
    /// Debit Cash $10,000 / Credit Revenue $10,000
    /// </summary>
    private static CreateJournalEntryRequest CreateValidRequest() => new()
    {
        Description = "Cash sale revenue recognition",
        EntryDate = DateTime.UtcNow,
        Lines = new List<CreateJournalEntryLineRequest>
        {
            new()
            {
                AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                Debit = 10000.00m,
                Credit = 0m,
                Description = "Cash received"
            },
            new()
            {
                AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                Debit = 0m,
                Credit = 10000.00m,
                Description = "Revenue earned"
            }
        }
    };

    // ========================================================================
    // Valid Requests
    // ========================================================================

    [Fact]
    public void Validate_WithValidBalancedEntry_ShouldHaveNoErrors()
    {
        // Arrange
        var request = CreateValidRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithMultiLineBalancedEntry_ShouldHaveNoErrors()
    {
        // Arrange - 3-line balanced entry: 2 debits, 1 credit
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                    Debit = 6000.00m, Credit = 0m,
                    Description = "Cash portion"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000002"),
                    Debit = 4000.00m, Credit = 0m,
                    Description = "AR portion"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                    Debit = 0m, Credit = 10000.00m,
                    Description = "Revenue earned"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // ========================================================================
    // Minimum Lines Validation
    // ========================================================================

    [Fact]
    public void Validate_WithNoLines_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { Lines = new List<CreateJournalEntryLineRequest>() };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Lines" &&
            e.ErrorMessage.Contains("at least", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithSingleLine_ShouldHaveValidationError()
    {
        // Arrange - a single line cannot be balanced
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                    Debit = 5000.00m, Credit = 0m,
                    Description = "Single debit"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Lines");
    }

    // ========================================================================
    // Balanced Entry Validation (Debits == Credits)
    // ========================================================================

    [Fact]
    public void Validate_WithUnbalancedEntry_ShouldHaveValidationError()
    {
        // Arrange - Debits 10000, Credits 8000 => not balanced
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                    Debit = 10000.00m, Credit = 0m,
                    Description = "Debit"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                    Debit = 0m, Credit = 8000.00m,
                    Description = "Credit"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.ErrorMessage.Contains("balanced", StringComparison.OrdinalIgnoreCase) ||
            e.ErrorMessage.Contains("equal", StringComparison.OrdinalIgnoreCase));
    }

    // ========================================================================
    // Debit/Credit Rules (per line)
    // ========================================================================

    [Fact]
    public void Validate_WithLineHavingBothDebitAndCredit_ShouldHaveValidationError()
    {
        // Arrange - a line cannot have both debit and credit amounts
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                    Debit = 5000.00m, Credit = 5000.00m,
                    Description = "Invalid: both debit and credit"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                    Debit = 0m, Credit = 5000.00m,
                    Description = "Credit"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName.StartsWith("Lines", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_WithLineHavingZeroDebitAndCredit_ShouldHaveValidationError()
    {
        // Arrange - a line with both debit and credit as zero is meaningless
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                    Debit = 0m, Credit = 0m,
                    Description = "Invalid: no amount"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                    Debit = 0m, Credit = 0m,
                    Description = "No amount"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithNegativeDebit_ShouldHaveValidationError()
    {
        // Arrange - negative debit is not allowed
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                    Debit = -100.00m, Credit = 0m,
                    Description = "Invalid negative debit"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                    Debit = 0m, Credit = 0m,
                    Description = "Credit"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithNegativeCredit_ShouldHaveValidationError()
    {
        // Arrange - negative credit is not allowed
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000001"),
                    Debit = 100.00m, Credit = 0m,
                    Description = "Debit"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                    Debit = 0m, Credit = -100.00m,
                    Description = "Invalid negative credit"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
    }

    // ========================================================================
    // Description Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyDescription_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with { Description = string.Empty };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description");
    }

    // ========================================================================
    // Entry Date Validation
    // ========================================================================

    [Fact]
    public void Validate_WithFutureEntryDate_ShouldHaveValidationError()
    {
        // Arrange - journal entries should not be posted for future dates
        var request = CreateValidRequest() with
        {
            EntryDate = DateTime.UtcNow.AddDays(30)
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EntryDate");
    }

    // ========================================================================
    // Account ID Validation
    // ========================================================================

    [Fact]
    public void Validate_WithEmptyAccountIdOnLine_ShouldHaveValidationError()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            Lines = new List<CreateJournalEntryLineRequest>
            {
                new()
                {
                    AccountId = Guid.Empty,  // Invalid
                    Debit = 10000.00m, Credit = 0m,
                    Description = "Invalid account"
                },
                new()
                {
                    AccountId = Guid.Parse("A0000000-0000-0000-0000-000000000006"),
                    Debit = 0m, Credit = 10000.00m,
                    Description = "Revenue"
                }
            }
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
