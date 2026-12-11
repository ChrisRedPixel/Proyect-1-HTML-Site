namespace CampusEvents.Services;

public sealed class CampusTimeProvider(string timeZoneId) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
}
