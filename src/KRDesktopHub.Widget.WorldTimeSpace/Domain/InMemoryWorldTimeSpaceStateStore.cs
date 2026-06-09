namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public sealed class InMemoryWorldTimeSpaceStateStore : IWorldTimeSpaceStateStore
{
    private readonly object _gate = new();
    private WorldTimeSpaceState _state = WorldTimeSpaceState.Default;

    public static InMemoryWorldTimeSpaceStateStore Shared { get; } = new();

    public WorldTimeSpaceState Load()
    {
        lock (_gate)
        {
            return new WorldTimeSpaceState(_state.VisibleCityIds.ToArray());
        }
    }

    public void Save(WorldTimeSpaceState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        lock (_gate)
        {
            _state = new WorldTimeSpaceState(state.VisibleCityIds.ToArray());
        }
    }
}
