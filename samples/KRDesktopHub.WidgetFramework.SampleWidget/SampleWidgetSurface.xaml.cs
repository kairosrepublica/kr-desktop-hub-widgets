using System.ComponentModel;
using System.Runtime.CompilerServices;
using KRDesktopHub.WidgetFramework.Contracts;
using KRDesktopHub.WidgetFramework.Layout;
using KRDesktopHub.WidgetFramework.Presentation;

namespace KRDesktopHub.WidgetFramework.SampleWidget;

public partial class SampleWidgetSurface : WidgetContentSurfaceBase, INotifyPropertyChanged
{
    private string _modeSummary = string.Empty;
    private string _detailSummary = string.Empty;

    public SampleWidgetSurface(WidgetSurfaceMountContext mountContext)
        : base(
            mountContext,
            new WidgetHeightBudget(
                PreferredExpandedHeightDipAt600: 150,
                MinimumCollapsedHeightDip: 44,
                MaximumRecommendedExpandedHeightDipAt600: 150,
                WideLayoutHeightBehavior: WidgetWideHeightBehavior.PreserveOrReduce,
                OverflowStrategy: "CoreHost host-level scrolling",
                CompactnessRationale: "Sample fixture stays intentionally compact."))
    {
        InitializeComponent();
        DataContext = this;
        RefreshText();
        InitializeSurface();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string ModeSummary
    {
        get => _modeSummary;
        private set => SetField(ref _modeSummary, value);
    }

    public string DetailSummary
    {
        get => _detailSummary;
        private set => SetField(ref _detailSummary, value);
    }

    protected override double MeasureExpandedDesiredHeightDip()
    {
        return ResponsiveMode switch
        {
            WidgetResponsiveMode.Baseline => 150,
            WidgetResponsiveMode.Wide => 142,
            WidgetResponsiveMode.ExtraWide => 136,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    protected override void OnResponsiveModeChanged(
        WidgetResponsiveMode previousMode,
        WidgetResponsiveMode nextMode)
    {
        RefreshText();
    }

    protected override void OnCollapsedChanged(bool collapsed)
    {
        RefreshText();
    }

    private void RefreshText()
    {
        ModeSummary = $"Mode: {ResponsiveMode}; host width: {HostWidthDip:0} DIP; collapsed: {IsWidgetCollapsed}.";
        DetailSummary = IsWidgetCollapsed
            ? "Collapsed content remains mounted at the framework minimum height."
            : "The sample surface reduces height as the host widens and never resizes the outer window.";
    }

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
