using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using KRDesktopHub.WidgetFramework.Contracts;
using KRDesktopHub.WidgetFramework.Presentation;
using KRDesktopHub.WidgetFramework.SampleWidget;

namespace KRDesktopHub.WidgetFramework.PreviewShell;

public partial class MainWindow : Window
{
    private readonly PreviewDesiredHeightSink _heightSink = new();
    private PreviewWidgetSelfActionSink? _selfActionSink;
    private WidgetFrame? _frame;

    public MainWindow()
    {
        InitializeComponent();
        WidthSelector.SelectedIndex = 0;
        Loaded += (_, _) => MountSample();
        _heightSink.HeightReported += (_, report) =>
        {
            StatusText.Text = $"Widget: {report.WidgetId}; desired full-frame height: {report.DesiredHeightDip:0} DIP; outer PreviewShell window remains fixed.";
        };
    }

    private void MountSample()
    {
        var width = ReadSelectedWidth();
        var factory = new SampleWidgetSurfaceFactory();
        var selfActionSink = new PreviewWidgetSelfActionSink(factory.WidgetId);
        _selfActionSink = selfActionSink;
        selfActionSink.CollapsedStateRequested += (_, report) =>
        {
            CollapsedToggle.IsChecked = report.Collapsed;
            StatusText.Text = $"Self action requested: persist collapsed={report.Collapsed} for {report.WidgetId}.";
        };
        selfActionSink.CloseSelfRequested += (_, report) =>
        {
            SurfaceHost.Content = null;
            _frame = null;
            StatusText.Text = $"Self action requested: close only {report.WidgetId}. PreviewShell unmounted that Widget frame. Use Mount Sample Widget to reopen it.";
        };

        var context = new WidgetSurfaceMountContext(
            factory.WidgetId,
            width,
            CollapsedToggle.IsChecked == true,
            _heightSink,
            selfActionSink);

        _frame = new WidgetFrame(
            factory,
            context,
            new WidgetFrameOptions(
                Title: "Framework Sample Widget",
                Subtitle: "Collapse, self-close-request and adaptive-height fixture"));
        SurfaceHost.Content = _frame;
        WidgetViewport.Width = width;
    }

    private void MountButton_OnClick(object sender, RoutedEventArgs e)
    {
        MountSample();
    }

    private void WidthSelector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var width = ReadSelectedWidth();
        WidgetViewport.Width = width;
        _frame?.ApplyHostWidth(width);
    }

    private void CollapsedToggle_OnChanged(object sender, RoutedEventArgs e)
    {
        _frame?.ApplyCollapsed(CollapsedToggle.IsChecked == true);
    }

    public void RunAutomatedSmokeReplay()
    {
        MountSample();

        var frame =
            _frame ??
            throw new InvalidOperationException(
                "Sample Widget frame did not mount.");

        Require(!frame.IsCollapsed, "Sample Widget must begin expanded.");
        Require(frame.LastReportedFrameHeightDip > 44, "Expanded Widget frame did not report a full-frame height.");

        frame.ApplyHostWidth(760);
        Require(frame.LastReportedFrameHeightDip > 44, "Wide-layout Widget frame did not report a full-frame height.");

        frame.ApplyCollapsed(true);
        Require(frame.IsCollapsed, "Widget frame did not collapse.");
        Require(Math.Abs(frame.LastReportedFrameHeightDip - 44) < 0.1, "Collapsed Widget frame did not report header-only height.");

        frame.ApplyCollapsed(false);
        Require(!frame.IsCollapsed, "Widget frame did not expand.");
        Require(frame.LastReportedFrameHeightDip > 44, "Expanded Widget frame did not restore content height.");

        frame.RequestCloseSelf();
        Require(_frame is null, "Self-close request did not unmount the current Widget frame.");
        Require(SurfaceHost.Content is null, "Self-close request left content mounted.");

        MountSample();
        _ =
            _frame ??
            throw new InvalidOperationException(
                "Sample Widget frame did not remount after self-close.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private double ReadSelectedWidth()
    {
        if (WidthSelector.SelectedItem is not ComboBoxItem item || item.Tag is not string raw)
        {
            return 600;
        }

        return double.Parse(raw, CultureInfo.InvariantCulture);
    }
}

public sealed class PreviewDesiredHeightSink : IWidgetDesiredHeightSink
{
    public event EventHandler<PreviewDesiredHeightReport>? HeightReported;

    public void ReportDesiredHeight(string widgetId, double desiredHeightDip)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetId);

        if (double.IsNaN(desiredHeightDip) || double.IsInfinity(desiredHeightDip) || desiredHeightDip <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(desiredHeightDip));
        }

        HeightReported?.Invoke(this, new PreviewDesiredHeightReport(widgetId, desiredHeightDip));
    }
}

public sealed class PreviewWidgetSelfActionSink : IWidgetSelfActionSink
{
    private readonly string _widgetId;

    public PreviewWidgetSelfActionSink(string widgetId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetId);
        _widgetId = widgetId;
    }

    public event EventHandler<PreviewCollapsedStateRequest>? CollapsedStateRequested;

    public event EventHandler<PreviewCloseSelfRequest>? CloseSelfRequested;

    public void RequestCollapsedState(bool collapsed)
    {
        CollapsedStateRequested?.Invoke(this, new PreviewCollapsedStateRequest(_widgetId, collapsed));
    }

    public void RequestCloseSelf()
    {
        CloseSelfRequested?.Invoke(this, new PreviewCloseSelfRequest(_widgetId));
    }
}

public sealed record PreviewDesiredHeightReport(string WidgetId, double DesiredHeightDip);

public sealed record PreviewCollapsedStateRequest(string WidgetId, bool Collapsed);

public sealed record PreviewCloseSelfRequest(string WidgetId);
