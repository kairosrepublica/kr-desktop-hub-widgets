using System.Windows.Controls;
using KRDesktopHub.WidgetFramework.Contracts;
using KRDesktopHub.WidgetFramework.Layout;

namespace KRDesktopHub.WidgetFramework.Presentation;

public abstract class WidgetContentSurfaceBase : UserControl
{
    private readonly WidgetSurfaceMountContext _mountContext;
    private readonly WidgetHeightBudget _heightBudget;
    private bool _initialized;

    protected WidgetContentSurfaceBase(
        WidgetSurfaceMountContext mountContext,
        WidgetHeightBudget heightBudget)
    {
        _mountContext = (mountContext ?? throw new ArgumentNullException(nameof(mountContext))).Validate();
        _heightBudget = (heightBudget ?? throw new ArgumentNullException(nameof(heightBudget))).Validate();
        HostWidthDip = _mountContext.InitialHostWidthDip;
        ResponsiveMode = WidgetResponsiveWidthPolicy.Resolve(HostWidthDip);
        IsWidgetCollapsed = _mountContext.InitiallyCollapsed;
    }

    public event EventHandler<WidgetDesiredHeightChangedEventArgs>? DesiredHeightChanged;

    public string WidgetId => _mountContext.WidgetId;

    public double HostWidthDip { get; private set; }

    public WidgetResponsiveMode ResponsiveMode { get; private set; }

    public bool IsWidgetCollapsed { get; private set; }

    public double LastDesiredHeightDip { get; private set; }

    protected WidgetHeightBudget HeightBudget => _heightBudget;

    protected void InitializeSurface()
    {
        if (_initialized)
        {
            throw new InvalidOperationException("Widget surface has already been initialized.");
        }

        _initialized = true;
        PublishDesiredHeight();
    }

    public void ApplyHostWidth(double hostWidthDip)
    {
        EnsureInitialized();
        var nextMode = WidgetResponsiveWidthPolicy.Resolve(hostWidthDip);
        var previousMode = ResponsiveMode;
        HostWidthDip = hostWidthDip;
        ResponsiveMode = nextMode;

        if (previousMode != nextMode)
        {
            OnResponsiveModeChanged(previousMode, nextMode);
        }

        PublishDesiredHeight();
    }

    public void ApplyCollapsed(bool collapsed)
    {
        EnsureInitialized();

        if (IsWidgetCollapsed == collapsed)
        {
            return;
        }

        IsWidgetCollapsed = collapsed;
        OnCollapsedChanged(collapsed);
        PublishDesiredHeight();
    }

    protected void RefreshDesiredHeight()
    {
        EnsureInitialized();
        PublishDesiredHeight();
    }

    protected abstract double MeasureExpandedDesiredHeightDip();

    protected virtual void OnResponsiveModeChanged(
        WidgetResponsiveMode previousMode,
        WidgetResponsiveMode nextMode)
    {
    }

    protected virtual void OnCollapsedChanged(bool collapsed)
    {
    }

    private void PublishDesiredHeight()
    {
        var measuredExpandedHeightDip = MeasureExpandedDesiredHeightDip();
        var desiredHeightDip = _heightBudget.ResolveDesiredHeight(
            IsWidgetCollapsed,
            ResponsiveMode,
            measuredExpandedHeightDip);

        LastDesiredHeightDip = desiredHeightDip;
        var snapshot = new WidgetLayoutSnapshot(
            WidgetId,
            HostWidthDip,
            ResponsiveMode,
            IsWidgetCollapsed,
            desiredHeightDip);

        _mountContext.DesiredHeightSink.ReportDesiredHeight(WidgetId, desiredHeightDip);
        DesiredHeightChanged?.Invoke(this, new WidgetDesiredHeightChangedEventArgs(snapshot));
    }

    private void EnsureInitialized()
    {
        if (!_initialized)
        {
            throw new InvalidOperationException("Call InitializeSurface after the derived control has initialized its visual tree.");
        }
    }
}
