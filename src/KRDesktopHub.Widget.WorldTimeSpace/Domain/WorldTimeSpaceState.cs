namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public sealed record WorldTimeSpaceState(IReadOnlyList<string> VisibleCityIds)
{
    public static WorldTimeSpaceState Default =>
        new(WorldTimeSpaceCityRegistry.DefaultVisibleCityIds.ToArray());
}
