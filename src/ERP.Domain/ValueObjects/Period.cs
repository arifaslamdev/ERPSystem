using ERP.Domain.Common;
using ERP.Domain.Exceptions;

namespace ERP.Domain.ValueObjects;

public class Period : ValueObject<Period>
{
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }

    public Period(DateTime startDate, DateTime endDate)
    {
        if (endDate < startDate)
            throw new BusinessRuleViolationException("PERIOD_INVALID_DATE_RANGE", "End date must be greater than or equal to start date.");

        StartDate = startDate;
        EndDate = endDate;
    }

    // Parameterless constructor for EF Core materialization
    private Period()
    {
        StartDate = DateTime.MinValue;
        EndDate = DateTime.MinValue;
    }

    public static Period Create(DateTime startDate, DateTime endDate) =>
        new(startDate, endDate);

    public static Period Today() =>
        new(DateTime.Today, DateTime.Today.AddDays(1).AddTicks(-1));

    public static Period ThisMonth()
    {
        var now = DateTime.Today;
        return new(new DateTime(now.Year, now.Month, 1),
            new DateTime(now.Year, now.Month, 1).AddMonths(1).AddTicks(-1));
    }

    public bool Contains(DateTime date) => date >= StartDate && date <= EndDate;

    public bool Contains(Period other) =>
        other.StartDate >= StartDate && other.EndDate <= EndDate;

    public bool Overlaps(Period other) => StartDate <= other.EndDate && EndDate >= other.StartDate;
    public bool OverlapsWith(Period other) => Overlaps(other);

    public static Period ForMonth(int year, int month) =>
        new(new DateTime(year, month, 1), new DateTime(year, month, DateTime.DaysInMonth(year, month)));

    public static Period ForYear(int year) =>
        new(new DateTime(year, 1, 1), new DateTime(year, 12, 31));

    public static Period SingleDay(DateTime date) =>
        new(date.Date, date.Date.AddDays(1).AddTicks(-1));

    public TimeSpan Duration => EndDate - StartDate;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StartDate;
        yield return EndDate;
    }

    public override string ToString() => $"{StartDate:d} - {EndDate:d}";
}