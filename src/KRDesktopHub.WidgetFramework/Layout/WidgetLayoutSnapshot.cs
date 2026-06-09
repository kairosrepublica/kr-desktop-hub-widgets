namespace KRDesktopHub.WidgetFramework.Layout;

public sealed record WidgetLayoutSnapshot(
    string WidgetId,
    double HostWidthDip,
    WidgetResponsiveMode ResponsiveMode,
    bool Collapsed,
    double DesiredHeightDip);
