namespace KRDesktopHub.WidgetFramework.Contracts;

/// <summary>
/// Capability-scoped actions for the currently mounted Widget only.
/// A Widget never receives an arbitrary target Widget identifier.
/// </summary>
public interface IWidgetSelfActionSink
{
    void RequestCollapsedState(bool collapsed);

    void RequestCloseSelf();
}
