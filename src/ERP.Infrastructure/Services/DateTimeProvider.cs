using ERP.Domain.Interfaces;

namespace ERP.Infrastructure.Services;
public class DateTimeProvider : IDateTimeProvider
{
public DateTime UtcNow => DateTime.UtcNow;
public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
}
