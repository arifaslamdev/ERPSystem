using FluentAssertions;
using ERP.Domain.Exceptions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Domain.Tests.ValueObjects;

public class PeriodTests
{
    // ========================================================================
    // Creation
    // ========================================================================

    [Fact]
    public void Create_WithValidStartAndEnd_ShouldSucceed()
    {
        // Arrange
        var start = new DateTime(2024, 1, 1);
        var end = new DateTime(2024, 12, 31);

        // Act
        var period = new Period(start, end);

        // Assert
        period.StartDate.Should().Be(start);
        period.EndDate.Should().Be(end);
    }

    [Fact]
    public void Create_WithSameStartAndEnd_ShouldSucceed()
    {
        // Arrange - a single-day period is valid
        var date = new DateTime(2024, 6, 15);

        // Act
        var period = new Period(date, date);

        // Assert
        period.StartDate.Should().Be(date);
        period.EndDate.Should().Be(date);
    }

    // ========================================================================
    // Validation - End Before Start
    // ========================================================================

    [Fact]
    public void Create_WithEndBeforeStart_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var start = new DateTime(2024, 12, 31);
        var end = new DateTime(2024, 1, 1);

        // Act
        var act = () => new Period(start, end);

        // Assert
        act.Should().Throw<BusinessRuleViolationException>()
           .WithMessage("*End*Start*");
    }

    [Fact]
    public void Create_WithEndOneDayBeforeStart_ShouldThrowBusinessRuleViolationException()
    {
        // Arrange
        var start = new DateTime(2024, 1, 2);
        var end = new DateTime(2024, 1, 1);

        // Act
        var act = () => new Period(start, end);

        // Assert
        act.Should().Throw<BusinessRuleViolationException>();
    }

    // ========================================================================
    // Contains (Single Date)
    // ========================================================================

    [Fact]
    public void Contains_DateWithinPeriod_ShouldReturnTrue()
    {
        // Arrange
        var period = new Period(
            new DateTime(2024, 1, 1),
            new DateTime(2024, 12, 31));

        // Act & Assert
        period.Contains(new DateTime(2024, 6, 15)).Should().BeTrue();
    }

    [Fact]
    public void Contains_StartDate_ShouldReturnTrue()
    {
        // Arrange
        var period = new Period(
            new DateTime(2024, 1, 1),
            new DateTime(2024, 12, 31));

        // Act & Assert - start date is inclusive
        period.Contains(new DateTime(2024, 1, 1)).Should().BeTrue();
    }

    [Fact]
    public void Contains_EndDate_ShouldReturnTrue()
    {
        // Arrange
        var period = new Period(
            new DateTime(2024, 1, 1),
            new DateTime(2024, 12, 31));

        // Act & Assert - end date is inclusive
        period.Contains(new DateTime(2024, 12, 31)).Should().BeTrue();
    }

    [Fact]
    public void Contains_DateBeforeStart_ShouldReturnFalse()
    {
        // Arrange
        var period = new Period(
            new DateTime(2024, 1, 1),
            new DateTime(2024, 12, 31));

        // Act & Assert
        period.Contains(new DateTime(2023, 12, 31)).Should().BeFalse();
    }

    [Fact]
    public void Contains_DateAfterEnd_ShouldReturnFalse()
    {
        // Arrange
        var period = new Period(
            new DateTime(2024, 1, 1),
            new DateTime(2024, 12, 31));

        // Act & Assert
        period.Contains(new DateTime(2025, 1, 1)).Should().BeFalse();
    }

    [Fact]
    public void Contains_SingleDayPeriod_SameDay_ShouldReturnTrue()
    {
        // Arrange
        var date = new DateTime(2024, 6, 15);
        var period = new Period(date, date);

        // Act & Assert
        period.Contains(date).Should().BeTrue();
    }

    // ========================================================================
    // Contains (Another Period)
    // ========================================================================

    [Fact]
    public void Contains_PeriodFullyInside_ShouldReturnTrue()
    {
        // Arrange
        var outer = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        var inner = new Period(new DateTime(2024, 3, 1), new DateTime(2024, 9, 30));

        // Act & Assert
        outer.Contains(inner).Should().BeTrue();
    }

    [Fact]
    public void Contains_IdenticalPeriod_ShouldReturnTrue()
    {
        // Arrange
        var period1 = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var period2 = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));

        // Act & Assert
        period1.Contains(period2).Should().BeTrue();
    }

    [Fact]
    public void Contains_PeriodPartiallyOverlapping_ShouldReturnFalse()
    {
        // Arrange
        var period = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var overlapping = new Period(new DateTime(2024, 3, 1), new DateTime(2024, 12, 31));

        // Act & Assert - partial overlap is not full containment
        period.Contains(overlapping).Should().BeFalse();
    }

    // ========================================================================
    // OverlapsWith
    // ========================================================================

    [Fact]
    public void OverlapsWith_OverlappingPeriods_ShouldReturnTrue()
    {
        // Arrange
        var a = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var b = new Period(new DateTime(2024, 3, 1), new DateTime(2024, 12, 31));

        // Act & Assert
        a.OverlapsWith(b).Should().BeTrue();
        b.OverlapsWith(a).Should().BeTrue(); // Symmetric
    }

    [Fact]
    public void OverlapsWith_NonOverlappingPeriods_ShouldReturnFalse()
    {
        // Arrange
        var a = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var b = new Period(new DateTime(2024, 7, 1), new DateTime(2024, 12, 31));

        // Act & Assert - adjacent but not overlapping
        a.OverlapsWith(b).Should().BeFalse();
    }

    [Fact]
    public void OverlapsWith_AdjacentPeriods_ShouldReturnFalse()
    {
        // Arrange - one period ends on the day another starts (no overlap)
        var a = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 3, 31));
        var b = new Period(new DateTime(2024, 4, 1), new DateTime(2024, 6, 30));

        // Act & Assert
        a.OverlapsWith(b).Should().BeFalse();
    }

    [Fact]
    public void OverlapsWith_CompletelyContainedPeriod_ShouldReturnTrue()
    {
        // Arrange
        var outer = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        var inner = new Period(new DateTime(2024, 3, 1), new DateTime(2024, 5, 31));

        // Act & Assert
        outer.OverlapsWith(inner).Should().BeTrue();
        inner.OverlapsWith(outer).Should().BeTrue();
    }

    [Fact]
    public void OverlapsWith_IdenticalPeriods_ShouldReturnTrue()
    {
        // Arrange
        var period1 = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var period2 = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));

        // Act & Assert
        period1.OverlapsWith(period2).Should().BeTrue();
    }

    [Fact]
    public void OverlapsWith_OneDayOverlap_ShouldReturnTrue()
    {
        // Arrange
        var a = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var b = new Period(new DateTime(2024, 6, 30), new DateTime(2024, 12, 31));

        // Act & Assert - share June 30
        a.OverlapsWith(b).Should().BeTrue();
    }

    // ========================================================================
    // Duration
    // ========================================================================

    [Fact]
    public void Duration_ShouldReturnCorrectDayCount()
    {
        // Arrange
        var period = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 1, 31));

        // Act
        var duration = period.Duration;

        // Assert
        duration.Days.Should().Be(30); // inclusive: 31 - 1 = 30 days between
    }

    [Fact]
    public void Duration_SingleDayPeriod_ShouldBeZeroDays()
    {
        // Arrange
        var date = new DateTime(2024, 6, 15);
        var period = new Period(date, date);

        // Act
        var duration = period.Duration;

        // Assert
        duration.Days.Should().Be(0);
    }

    // ========================================================================
    // Equality
    // ========================================================================

    [Fact]
    public void Equals_SamePeriods_ShouldBeEqual()
    {
        // Arrange
        var a = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var b = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));

        // Assert
        a.Should().Be(b);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Equals_DifferentPeriods_ShouldNotBeEqual()
    {
        // Arrange
        var a = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var b = new Period(new DateTime(2024, 7, 1), new DateTime(2024, 12, 31));

        // Assert
        a.Should().NotBe(b);
    }

    // ========================================================================
    // Factory Methods
    // ========================================================================

    [Fact]
    public void ForMonth_ShouldCreateCorrectMonthlyPeriod()
    {
        // Act
        var period = Period.ForMonth(2024, 6);

        // Assert
        period.StartDate.Should().Be(new DateTime(2024, 6, 1));
        period.EndDate.Should().Be(new DateTime(2024, 6, 30));
    }

    [Fact]
    public void ForMonth_FebruaryLeapYear_ShouldHave29Days()
    {
        // Act
        var period = Period.ForMonth(2024, 2);

        // Assert
        period.StartDate.Should().Be(new DateTime(2024, 2, 1));
        period.EndDate.Should().Be(new DateTime(2024, 2, 29));
    }

    [Fact]
    public void ForMonth_FebruaryNonLeapYear_ShouldHave28Days()
    {
        // Act
        var period = Period.ForMonth(2023, 2);

        // Assert
        period.StartDate.Should().Be(new DateTime(2023, 2, 1));
        period.EndDate.Should().Be(new DateTime(2023, 2, 28));
    }

    [Fact]
    public void ForYear_ShouldCreateCorrectYearlyPeriod()
    {
        // Act
        var period = Period.ForYear(2024);

        // Assert
        period.StartDate.Should().Be(new DateTime(2024, 1, 1));
        period.EndDate.Should().Be(new DateTime(2024, 12, 31));
    }

    // ========================================================================
    // ToString
    // ========================================================================

    [Fact]
    public void ToString_ShouldReturnFormattedPeriod()
    {
        // Arrange
        var period = new Period(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));

        // Act
        var str = period.ToString();

        // Assert
        str.Should().Contain("2024");
    }
}
