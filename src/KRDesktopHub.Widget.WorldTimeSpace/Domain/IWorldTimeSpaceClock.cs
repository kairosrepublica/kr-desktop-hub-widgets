namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public interface IWorldTimeSpaceClock
{
    DateTimeOffset UtcNow { get; }
}

public sealed class SystemWorldTimeSpaceClock : IWorldTimeSpaceClock
{
    public static SystemWorldTimeSpaceClock Instance { get; } = new();

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
