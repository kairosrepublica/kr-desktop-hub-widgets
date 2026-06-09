namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public static class WorldTimeSpaceCityRegistry
{
    public const string LocalCityId = "local";

    private static readonly IReadOnlyList<WorldTimeSpaceCity> Cities =
    [
        new(LocalCityId, "Local", TimeZoneInfo.Local.Id, TimeZoneInfo.Local.Id, IsProtected: true),
        new("lisbon", "Lisbon", "Europe/Lisbon", "GMT Standard Time"),
        new("istanbul", "Istanbul", "Europe/Istanbul", "Turkey Standard Time"),
        new("hong-kong", "Hong Kong", "Asia/Hong_Kong", "China Standard Time"),
        new("vancouver", "Vancouver", "America/Vancouver", "Pacific Standard Time"),
        new("new-york", "New York", "America/New_York", "Eastern Standard Time"),
        new("london", "London", "Europe/London", "GMT Standard Time"),
        new("paris", "Paris", "Europe/Paris", "Romance Standard Time"),
        new("dubai", "Dubai", "Asia/Dubai", "Arabian Standard Time"),
        new("singapore", "Singapore", "Asia/Singapore", "Singapore Standard Time"),
        new("shanghai", "Shanghai", "Asia/Shanghai", "China Standard Time"),
        new("tokyo", "Tokyo", "Asia/Tokyo", "Tokyo Standard Time"),
        new("sydney", "Sydney", "Australia/Sydney", "AUS Eastern Standard Time"),
        new("los-angeles", "Los Angeles", "America/Los_Angeles", "Pacific Standard Time"),
        new("sao-paulo", "São Paulo", "America/Sao_Paulo", "E. South America Standard Time"),
        new("mexico-city", "Mexico City", "America/Mexico_City", "Central Standard Time (Mexico)"),
        new("toronto", "Toronto", "America/Toronto", "Eastern Standard Time"),
        new("chicago", "Chicago", "America/Chicago", "Central Standard Time"),
        new("delhi", "Delhi", "Asia/Kolkata", "India Standard Time"),
        new("seoul", "Seoul", "Asia/Seoul", "Korea Standard Time"),
        new("taipei", "Taipei", "Asia/Taipei", "Taipei Standard Time"),
        new("bangkok", "Bangkok", "Asia/Bangkok", "SE Asia Standard Time"),
        new("jakarta", "Jakarta", "Asia/Jakarta", "SE Asia Standard Time"),
        new("cairo", "Cairo", "Africa/Cairo", "Egypt Standard Time"),
        new("johannesburg", "Johannesburg", "Africa/Johannesburg", "South Africa Standard Time")
    ];

    public static IReadOnlyList<string> DefaultVisibleCityIds { get; } =
    [
        LocalCityId,
        "lisbon",
        "istanbul",
        "hong-kong",
        "vancouver",
        "new-york"
    ];

    public static IReadOnlyList<WorldTimeSpaceCity> All => Cities;

    public static WorldTimeSpaceCity GetRequired(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return Cities.FirstOrDefault(city => string.Equals(city.Id, id, StringComparison.OrdinalIgnoreCase))
            ?? throw new KeyNotFoundException($"Unknown World Time-Space city: {id}");
    }

    public static bool Contains(string id) =>
        Cities.Any(city => string.Equals(city.Id, id, StringComparison.OrdinalIgnoreCase));
}
