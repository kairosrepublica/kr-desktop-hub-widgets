using System.Windows;
using System.Windows.Controls;
using KRDesktopHub.WidgetFramework.Contracts;
using KRDesktopHub.WidgetFramework.Layout;

namespace KRDesktopHub.WidgetFramework.Presentation;

public partial class WidgetFrame : UserControl
{
    private readonly WidgetSurfaceMountContext _hostMountContext;
    private readonly WidgetFrameOptions _options;
    private readonly WidgetContentHeightRelay _contentHeightRelay;
    private readonly FrameworkElement _contentSurface;
    private double _declaredContentDesiredHeightDip;
    private double _measuredContentHeightDip;
    private double _lastReportedFrameHeightDip;
    private bool _collapsed;

    public WidgetFrame(
        IWidgetContentSurfaceFactory contentSurfaceFactory,
        WidgetSurfaceMountContext hostMountContext,
        WidgetFrameOptions options)
    {
        ArgumentNullException.ThrowIfNull(contentSurfaceFactory);
        _hostMountContext = (hostMountContext ?? throw new ArgumentNullException(nameof(hostMountContext))).Validate();
        _options = (options ?? throw new ArgumentNullException(nameof(options))).Validate();

        if (!string.Equals(contentSurfaceFactory.WidgetId, _hostMountContext.WidgetId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Factory {contentSurfaceFactory.WidgetId} cannot mount Widget {_hostMountContext.WidgetId}.");
        }

        InitializeComponent();
        HeaderBorder.Height = _options.HeaderHeightDip;
        TitleText.Text = _options.Title;
        SubtitleText.Text = _options.Subtitle ?? string.Empty;
        SubtitleText.Visibility = string.IsNullOrWhiteSpace(_options.Subtitle)
            ? Visibility.Collapsed
            : Visibility.Visible;
        CollapseButton.Visibility = _options.CanCollapse ? Visibility.Visible : Visibility.Collapsed;
        CloseButton.Visibility = _options.CanClose ? Visibility.Visible : Visibility.Collapsed;

        _contentHeightRelay = new WidgetContentHeightRelay(OnContentDesiredHeightReported);
        var contentMountContext = _hostMountContext with
        {
            DesiredHeightSink = _contentHeightRelay
        };
        _contentSurface = contentSurfaceFactory.Create(contentMountContext);
        BodyPresenter.Content = _contentSurface;

        Loaded += (_, _) => ReportAdaptiveFrameHeight();
        ApplyCollapsedCore(_hostMountContext.InitiallyCollapsed, notifyHost: false);
    }

    public string WidgetId => _hostMountContext.WidgetId;

    public bool IsCollapsed => _collapsed;

    public double LastReportedFrameHeightDip => _lastReportedFrameHeightDip;

    public FrameworkElement ContentSurface => _contentSurface;

    public void ApplyHostWidth(double hostWidthDip)
    {
        _ = WidgetResponsiveWidthPolicy.Resolve(hostWidthDip);

        if (_contentSurface is WidgetContentSurfaceBase managedSurface)
        {
            managedSurface.ApplyHostWidth(hostWidthDip);
        }

        ReportAdaptiveFrameHeight();
    }

    public void ApplyCollapsed(bool collapsed)
    {
        ApplyCollapsedCore(collapsed, notifyHost: false);
    }

    public void RequestCloseSelf()
    {
        if (!_options.CanClose)
        {
            return;
        }

        _hostMountContext.SelfActionSink.RequestCloseSelf();
    }

    private void CollapseButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (!_options.CanCollapse)
        {
            return;
        }

        ApplyCollapsedCore(!_collapsed, notifyHost: true);
    }

    private void CloseButton_OnClick(object sender, RoutedEventArgs e)
    {
        RequestCloseSelf();
    }

    private void ApplyCollapsedCore(bool collapsed, bool notifyHost)
    {
        if (_collapsed == collapsed && BodyPresenter.Visibility == (collapsed ? Visibility.Collapsed : Visibility.Visible))
        {
            ReportAdaptiveFrameHeight();
            return;
        }

        _collapsed = collapsed;
        BodyPresenter.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        CollapseButton.Content = collapsed ? "+" : "-";
        CollapseButton.ToolTip = collapsed ? "Expand Widget" : "Collapse Widget";

        if (_contentSurface is WidgetContentSurfaceBase managedSurface)
        {
            managedSurface.ApplyCollapsed(collapsed);
        }

        ReportAdaptiveFrameHeight();

        if (notifyHost)
        {
            _hostMountContext.SelfActionSink.RequestCollapsedState(collapsed);
        }
    }

    private void BodyPresenter_OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (!_collapsed && e.NewSize.Height > 0)
        {
            _measuredContentHeightDip = e.NewSize.Height;
            ReportAdaptiveFrameHeight();
        }
    }

    private void OnContentDesiredHeightReported(string widgetId, double contentDesiredHeightDip)
    {
        if (!string.Equals(widgetId, WidgetId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Unexpected content-height report for Widget {widgetId}.");
        }

        if (double.IsNaN(contentDesiredHeightDip) ||
            double.IsInfinity(contentDesiredHeightDip) ||
            contentDesiredHeightDip <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(contentDesiredHeightDip));
        }

        _declaredContentDesiredHeightDip = contentDesiredHeightDip;
        ReportAdaptiveFrameHeight();
    }

    private void ReportAdaptiveFrameHeight()
    {
        var contentHeight = _declaredContentDesiredHeightDip;
        if (!_collapsed && BodyPresenter.DesiredSize.Height > 0)
        {
            contentHeight = BodyPresenter.DesiredSize.Height;
        }
        else if (!_collapsed && _measuredContentHeightDip > 0)
        {
            contentHeight = _measuredContentHeightDip;
        }

        if (!_collapsed && contentHeight <= 0)
        {
            return;
        }

        var frameHeight = WidgetFrameHeightPolicy.Resolve(
            _collapsed,
            _options.HeaderHeightDip,
            contentHeight);

        if (Math.Abs(frameHeight - _lastReportedFrameHeightDip) < 0.1)
        {
            return;
        }

        _lastReportedFrameHeightDip = frameHeight;
        _hostMountContext.DesiredHeightSink.ReportDesiredHeight(WidgetId, frameHeight);
    }

    private sealed class WidgetContentHeightRelay : IWidgetDesiredHeightSink
    {
        private readonly Action<string, double> _report;

        public WidgetContentHeightRelay(Action<string, double> report)
        {
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        public void ReportDesiredHeight(string widgetId, double desiredHeightDip)
        {
            _report(widgetId, desiredHeightDip);
        }
    }
}
