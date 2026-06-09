using KRDesktopHub.WidgetFramework.Layout;

namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public static class WorldTimeSpaceLayoutPolicy
{
    public const double DefaultFullFrameHeightDip = 220;
    public const double FrameHeaderHeightDip = 44;
    public const double DefaultContentHeightDip = DefaultFullFrameHeightDip - FrameHeaderHeightDip;
    public const double AdditionalRowHeightDip = 48;

    public static int ResolveColumns(WidgetResponsiveMode mode) =>
        mode switch
        {
            WidgetResponsiveMode.Baseline => 4,
            WidgetResponsiveMode.Wide => 5,
            WidgetResponsiveMode.ExtraWide => 6,
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };

    public static int ResolveRows(int visibleCityCount, WidgetResponsiveMode mode)
    {
        if (visibleCityCount <= 0 || visibleCityCount > WorldTimeSpaceModel.MaximumVisibleCities)
        {
            throw new ArgumentOutOfRangeException(nameof(visibleCityCount));
        }

        var columns = ResolveColumns(mode);
        return Math.Max(2, (int)Math.Ceiling(visibleCityCount / (double)columns));
    }

    public static double ResolveContentHeightDip(int visibleCityCount, WidgetResponsiveMode mode)
    {
        var rows = ResolveRows(visibleCityCount, mode);
        return DefaultContentHeightDip + Math.Max(0, rows - 2) * AdditionalRowHeightDip;
    }
}
