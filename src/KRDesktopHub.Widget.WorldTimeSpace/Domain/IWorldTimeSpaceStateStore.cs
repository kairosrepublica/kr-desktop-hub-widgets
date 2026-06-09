namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public interface IWorldTimeSpaceStateStore
{
    WorldTimeSpaceState Load();

    void Save(WorldTimeSpaceState state);
}
