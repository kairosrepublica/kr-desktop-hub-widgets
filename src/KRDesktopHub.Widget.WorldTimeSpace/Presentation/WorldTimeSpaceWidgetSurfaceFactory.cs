using System.Windows;
using KRDesktopHub.Widget.WorldTimeSpace.Domain;
using KRDesktopHub.WidgetFramework.Contracts;

namespace KRDesktopHub.Widget.WorldTimeSpace.Presentation;

public sealed class WorldTimeSpaceWidgetSurfaceFactory : IWidgetContentSurfaceFactory
{
    public const string StableWidgetId = "kr.world-time-space";

    private readonly IWorldTimeSpaceStateStore _stateStore;
    private readonly IWorldTimeSpaceClock _clock;
    private readonly WorldTimeSpaceHolidayPack _holidayPack;

    public WorldTimeSpaceWidgetSurfaceFactory()
        : this(
            InMemoryWorldTimeSpaceStateStore.Shared,
            SystemWorldTimeSpaceClock.Instance,
            WorldTimeSpaceHolidayPack.LoadEmbedded2026Baseline())
    {
    }

    internal WorldTimeSpaceWidgetSurfaceFactory(
        IWorldTimeSpaceStateStore stateStore,
        IWorldTimeSpaceClock clock,
        WorldTimeSpaceHolidayPack holidayPack)
    {
        _stateStore = stateStore ?? throw new ArgumentNullException(nameof(stateStore));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _holidayPack = holidayPack ?? throw new ArgumentNullException(nameof(holidayPack));
    }

    public string WidgetId => StableWidgetId;

    public FrameworkElement Create(WidgetSurfaceMountContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!string.Equals(context.WidgetId, WidgetId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Factory {WidgetId} cannot mount Widget {context.WidgetId}.");
        }

        return new WorldTimeSpaceWidgetSurface(context, _stateStore, _clock, _holidayPack);
    }
}
