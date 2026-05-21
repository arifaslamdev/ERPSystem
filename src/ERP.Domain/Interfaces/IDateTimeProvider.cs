namespace ERP.Domain.Interfaces;
public interface IDateTimeProvider
{
DateTime UtcNow { get; }
DateOnly UtcToday => DateOnly.FromDateTime(UtcNow);
}
