namespace KRDesktopHub.WidgetFramework.Contracts;

public interface IWidgetDesiredHeightSink
{
    void ReportDesiredHeight(string widgetId, double desiredHeightDip);
}
