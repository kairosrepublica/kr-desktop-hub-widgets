using System.Windows;
using KRDesktopHub.WidgetFramework.Contracts;

namespace KRDesktopHub.WidgetFramework.SampleWidget;

public sealed class SampleWidgetSurfaceFactory : IWidgetContentSurfaceFactory
{
    public string WidgetId => "kr.framework-sample";

    public FrameworkElement Create(WidgetSurfaceMountContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!string.Equals(context.WidgetId, WidgetId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Factory {WidgetId} cannot mount Widget {context.WidgetId}.");
        }

        return new SampleWidgetSurface(context);
    }
}
