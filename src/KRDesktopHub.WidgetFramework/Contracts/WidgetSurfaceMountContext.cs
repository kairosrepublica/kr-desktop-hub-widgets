using KRDesktopHub.WidgetFramework.Layout;

namespace KRDesktopHub.WidgetFramework.Contracts;

public sealed record WidgetSurfaceMountContext(
    string WidgetId,
    double InitialHostWidthDip,
    bool InitiallyCollapsed,
    IWidgetDesiredHeightSink DesiredHeightSink,
    IWidgetSelfActionSink SelfActionSink)
{
    public WidgetSurfaceMountContext Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(WidgetId);
        ArgumentNullException.ThrowIfNull(DesiredHeightSink);
        ArgumentNullException.ThrowIfNull(SelfActionSink);

        _ = WidgetResponsiveWidthPolicy.Resolve(InitialHostWidthDip);
        return this;
    }
}
