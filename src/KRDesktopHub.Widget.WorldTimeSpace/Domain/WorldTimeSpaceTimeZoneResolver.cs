namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public static class WorldTimeSpaceTimeZoneResolver
{
    public static TimeZoneInfo Resolve(WorldTimeSpaceCity city)
    {
        ArgumentNullException.ThrowIfNull(city);

        if (string.Equals(city.Id, WorldTimeSpaceCityRegistry.LocalCityId, StringComparison.OrdinalIgnoreCase))
        {
            return TimeZoneInfo.Local;
        }

        foreach (var candidate in new[] { city.IanaTimeZoneId, city.WindowsTimeZoneId })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(candidate);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        throw new TimeZoneNotFoundException(
            $"Unable to resolve either {city.IanaTimeZoneId} or {city.WindowsTimeZoneId} for {city.DisplayName}.");
    }

    public static DateTimeOffset Convert(DateTimeOffset instant, WorldTimeSpaceCity city) =>
        TimeZoneInfo.ConvertTime(instant, Resolve(city));
}
