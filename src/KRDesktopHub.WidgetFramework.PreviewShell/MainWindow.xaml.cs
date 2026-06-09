using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using KRDesktopHub.Widget.WorldTimeSpace.Presentation;
using KRDesktopHub.WidgetFramework.Contracts;
using KRDesktopHub.WidgetFramework.Presentation;
using KRDesktopHub.WidgetFramework.SampleWidget;

namespace KRDesktopHub.WidgetFramework.PreviewShell;

public partial class MainWindow : Window
{
    private readonly PreviewDesiredHeightSink _heightSink = new();
    private WidgetFrame? _frame;

    public MainWindow()
    {
        InitializeComponent();
        WidgetSelector.SelectedIndex = 0;
        WidthSelector.SelectedIndex = 0;
        Loaded += (_, _) => MountSelected();
        _heightSink.HeightReported += (_, report) =>
        {
            StatusText.Text = $"Widget: {report.WidgetId}; desired full-frame height: {report.DesiredHeightDip:0} DIP; outer PreviewShell window remains fixed.";
        };
    }

    private void MountSelected()
    {
        var selected = ReadSelectedWidget();
        if (string.Equals(selected, "world-time-space", StringComparison.OrdinalIgnoreCase))
        {
            MountWorldTimeSpace();
            return;
        }

        MountSample();
    }

    private void MountSample()
    {
        MountFrame(
            new SampleWidgetSurfaceFactory(),
            new WidgetFrameOptions(
                Title: "Framework Sample Widget",
                Subtitle: "Collapse, self-close-request and adaptive-height fixture"));
    }

    private void MountWorldTimeSpace()
    {
        MountFrame(
            new WorldTimeSpaceWidgetSurfaceFactory(),
            new WidgetFrameOptions(
                Title: "KR World Time-Space",
                Subtitle: "Local-first global time comparison"));
    }

    private void MountFrame(
        IWidgetContentSurfaceFactory factory,
        WidgetFrameOptions options)
    {
        var width = ReadSelectedWidth();
        var selfActionSink = new PreviewWidgetSelfActionSink(factory.WidgetId);
        selfActionSink.CollapsedStateRequested += (_, report) =>
        {
            CollapsedToggle.IsChecked = report.Collapsed;
            StatusText.Text = $"Self action requested: persist collapsed={report.Collapsed} for {report.WidgetId}.";
        };
        selfActionSink.CloseSelfRequested += (_, report) =>
        {
            SurfaceHost.Content = null;
            _frame = null;
            StatusText.Text = $"Self action requested: close only {report.WidgetId}. PreviewShell unmounted that Widget frame. Use Mount selected Widget to reopen it.";
        };

        var context = new WidgetSurfaceMountContext(
            factory.WidgetId,
            width,
            CollapsedToggle.IsChecked == true,
            _heightSink,
            selfActionSink);

        _frame = new WidgetFrame(factory, context, options);
        SurfaceHost.Content = _frame;
        WidgetViewport.Width = width;
    }

    private void MountButton_OnClick(object sender, RoutedEventArgs e) =>
        MountSelected();

    private void WidgetSelector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
        {
            MountSelected();
        }
    }

    private void WidthSelector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var width = ReadSelectedWidth();
        WidgetViewport.Width = width;
        _frame?.ApplyHostWidth(width);
    }

    private void CollapsedToggle_OnChanged(object sender, RoutedEventArgs e) =>
        _frame?.ApplyCollapsed(CollapsedToggle.IsChecked == true);

    public void RunAutomatedSmokeReplay()
    {
        MountSample();
        var frame = _frame ?? throw new InvalidOperationException("Sample Widget frame did not mount.");
        Require(!frame.IsCollapsed, "Sample Widget must begin expanded.");
        Require(frame.LastReportedFrameHeightDip > 44, "Expanded Sample Widget frame did not report full height.");
        frame.ApplyHostWidth(760);
        frame.ApplyCollapsed(true);
        Require(Math.Abs(frame.LastReportedFrameHeightDip - 44) < 0.1, "Collapsed Sample Widget frame did not report header-only height.");
        frame.ApplyCollapsed(false);
        frame.RequestCloseSelf();
        Require(_frame is null, "Sample Widget self-close did not unmount only itself.");

        MountWorldTimeSpace();
        var worldFrame = _frame ?? throw new InvalidOperationException("World Time-Space frame did not mount.");
        var worldSurface = worldFrame.ContentSurface as WorldTimeSpaceWidgetSurface
            ?? throw new InvalidOperationException("World Time-Space surface did not mount.");
        Require(worldSurface.VisibleCityCount == 6, "World Time-Space default city set changed unexpectedly.");
        Require(Math.Abs(worldFrame.LastReportedFrameHeightDip - 220) < 0.1, "World Time-Space default full-frame height must be 220 DIP.");
        Require(worldSurface.AddCityForTesting("london"), "World Time-Space could not add London.");
        Require(worldSurface.AddCityForTesting("paris"), "World Time-Space could not add Paris.");
        Require(worldSurface.AddCityForTesting("dubai"), "World Time-Space could not add Dubai.");
        worldSurface.UpdateLayout();
        worldFrame.UpdateLayout();
        Require(worldSurface.VisibleCityCount == 9, "World Time-Space growth fixture must contain nine cities.");
        Require(worldFrame.LastReportedFrameHeightDip > 220, "World Time-Space did not increase height after a third baseline row appeared.");
        Require(worldSurface.RemoveCityForTesting("dubai"), "World Time-Space could not remove Dubai.");
        worldSurface.UpdateLayout();
        worldFrame.UpdateLayout();
        Require(Math.Abs(worldFrame.LastReportedFrameHeightDip - 220) < 0.1, "World Time-Space did not shrink after returning to two baseline rows.");
        Require(!worldSurface.RemoveCityForTesting("local"), "World Time-Space removed protected Local city.");
        worldFrame.ApplyCollapsed(true);
        Require(Math.Abs(worldFrame.LastReportedFrameHeightDip - 44) < 0.1, "World Time-Space collapsed frame did not report header-only height.");
        worldFrame.ApplyCollapsed(false);
        worldFrame.RequestCloseSelf();
        Require(_frame is null, "World Time-Space self-close did not unmount only itself.");
        MountWorldTimeSpace();
        var remounted = _frame?.ContentSurface as WorldTimeSpaceWidgetSurface
            ?? throw new InvalidOperationException("World Time-Space did not remount.");
        Require(remounted.IsCityVisible("london"), "World Time-Space in-memory state did not persist across PreviewShell remount.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private string ReadSelectedWidget()
    {
        if (WidgetSelector.SelectedItem is not ComboBoxItem item || item.Tag is not string value)
        {
            return "sample";
        }

        return value;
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

    public void RequestCollapsedState(bool collapsed) =>
        CollapsedStateRequested?.Invoke(this, new PreviewCollapsedStateRequest(_widgetId, collapsed));

    public void RequestCloseSelf() =>
        CloseSelfRequested?.Invoke(this, new PreviewCloseSelfRequest(_widgetId));
}

public sealed record PreviewDesiredHeightReport(string WidgetId, double DesiredHeightDip);

public sealed record PreviewCollapsedStateRequest(string WidgetId, bool Collapsed);

public sealed record PreviewCloseSelfRequest(string WidgetId);
