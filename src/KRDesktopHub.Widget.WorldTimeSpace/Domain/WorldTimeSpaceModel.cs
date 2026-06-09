namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public sealed class WorldTimeSpaceModel
{
    public const int MaximumVisibleCities = 21;

    private readonly IWorldTimeSpaceStateStore _stateStore;
    private readonly List<string> _visibleCityIds;

    public WorldTimeSpaceModel(IWorldTimeSpaceStateStore stateStore)
    {
        _stateStore = stateStore ?? throw new ArgumentNullException(nameof(stateStore));
        _visibleCityIds = Normalize(_stateStore.Load()).ToList();
        Persist();
    }

    public IReadOnlyList<string> VisibleCityIds => _visibleCityIds;

    public IReadOnlyList<WorldTimeSpaceCity> VisibleCities =>
        _visibleCityIds.Select(WorldTimeSpaceCityRegistry.GetRequired).ToArray();

    public IReadOnlyList<WorldTimeSpaceCity> AvailableCities =>
        WorldTimeSpaceCityRegistry.All
            .Where(city => !_visibleCityIds.Contains(city.Id, StringComparer.OrdinalIgnoreCase))
            .ToArray();

    public bool AddCity(string cityId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cityId);
        if (_visibleCityIds.Count >= MaximumVisibleCities ||
            !WorldTimeSpaceCityRegistry.Contains(cityId) ||
            _visibleCityIds.Contains(cityId, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        _visibleCityIds.Add(cityId);
        Persist();
        return true;
    }

    public bool RemoveCity(string cityId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cityId);
        if (string.Equals(cityId, WorldTimeSpaceCityRegistry.LocalCityId, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var removed = _visibleCityIds.RemoveAll(id => string.Equals(id, cityId, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed)
        {
            Persist();
        }

        return removed;
    }

    private static IReadOnlyList<string> Normalize(WorldTimeSpaceState? state)
    {
        var normalized = new List<string> { WorldTimeSpaceCityRegistry.LocalCityId };
        foreach (var id in state?.VisibleCityIds ?? WorldTimeSpaceCityRegistry.DefaultVisibleCityIds)
        {
            if (normalized.Count >= MaximumVisibleCities)
            {
                break;
            }

            if (!WorldTimeSpaceCityRegistry.Contains(id) ||
                normalized.Contains(id, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            normalized.Add(id);
        }

        return normalized;
    }

    private void Persist() =>
        _stateStore.Save(new WorldTimeSpaceState(_visibleCityIds.ToArray()));
}
