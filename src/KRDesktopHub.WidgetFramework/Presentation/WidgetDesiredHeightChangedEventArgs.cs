using KRDesktopHub.WidgetFramework.Layout;

namespace KRDesktopHub.WidgetFramework.Presentation;

public sealed class WidgetDesiredHeightChangedEventArgs : EventArgs
{
    public WidgetDesiredHeightChangedEventArgs(WidgetLayoutSnapshot snapshot)
    {
        Snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
    }

    public WidgetLayoutSnapshot Snapshot { get; }
}
