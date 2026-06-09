using System.Windows;

namespace KRDesktopHub.WidgetFramework.Contracts;

public interface IWidgetContentSurfaceFactory
{
    string WidgetId { get; }

    FrameworkElement Create(WidgetSurfaceMountContext context);
}
