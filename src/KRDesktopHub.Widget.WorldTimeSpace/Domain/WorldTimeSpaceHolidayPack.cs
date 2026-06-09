using System.Reflection;
using System.Text.Json;

namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public sealed class WorldTimeSpaceHolidayPack
{
    private readonly IReadOnlyDictionary<string, HashSet<string>> _datesByZone;

    private WorldTimeSpaceHolidayPack(
        string packId,
        string coverageNote,
        IReadOnlyDictionary<string, HashSet<string>> datesByZone)
    {
        PackId = packId;
        CoverageNote = coverageNote;
        _datesByZone = datesByZone;
    }

    public string PackId { get; }

    public string CoverageNote { get; }

    public static WorldTimeSpaceHolidayPack LoadEmbedded2026Baseline()
    {
        var assembly = typeof(WorldTimeSpaceHolidayPack).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .Single(name => name.EndsWith("holiday-pack-2026-v1.json", StringComparison.OrdinalIgnoreCase));
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded holiday resource missing: {resourceName}");
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        var packId = root.GetProperty("pack_id").GetString()
            ?? throw new InvalidOperationException("holiday pack id missing");
        var coverageNote = root.GetProperty("coverage_note").GetString()
            ?? throw new InvalidOperationException("holiday coverage note missing");
        var result = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var property in root.GetProperty("fixed_date_holidays_by_zone").EnumerateObject())
        {
            result[property.Name] = property.Value
                .EnumerateArray()
                .Select(value => value.GetString() ?? throw new InvalidOperationException("holiday date missing"))
                .ToHashSet(StringComparer.Ordinal);
        }

        return new WorldTimeSpaceHolidayPack(packId, coverageNote, result);
    }

    public bool IsHoliday(DateTimeOffset instant, WorldTimeSpaceCity city)
    {
        ArgumentNullException.ThrowIfNull(city);
        var local = WorldTimeSpaceTimeZoneResolver.Convert(instant, city);
        var key = $"{local:MM-dd}";
        foreach (var zoneId in HolidayZoneCandidates(city))
        {
            if (_datesByZone.TryGetValue(zoneId, out var dates) && dates.Contains(key))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<string> HolidayZoneCandidates(WorldTimeSpaceCity city)
    {
        yield return city.IanaTimeZoneId;
        yield return city.WindowsTimeZoneId;
        if (!string.Equals(city.Id, WorldTimeSpaceCityRegistry.LocalCityId, StringComparison.OrdinalIgnoreCase))
        {
            yield break;
        }

        var localId = TimeZoneInfo.Local.Id;
        var alias = WorldTimeSpaceCityRegistry.All
            .FirstOrDefault(candidate =>
                !string.Equals(candidate.Id, WorldTimeSpaceCityRegistry.LocalCityId, StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(candidate.IanaTimeZoneId, localId, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(candidate.WindowsTimeZoneId, localId, StringComparison.OrdinalIgnoreCase)));
        if (alias is not null)
        {
            yield return alias.IanaTimeZoneId;
        }
    }
}
