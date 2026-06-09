namespace KRDesktopHub.WidgetFramework.Layout;

public sealed record WidgetHeightBudget(
    double PreferredExpandedHeightDipAt600,
    double MinimumCollapsedHeightDip,
    double MaximumRecommendedExpandedHeightDipAt600,
    WidgetWideHeightBehavior WideLayoutHeightBehavior,
    string OverflowStrategy,
    string CompactnessRationale)
{
    public WidgetHeightBudget Validate()
    {
        if (PreferredExpandedHeightDipAt600 <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PreferredExpandedHeightDipAt600));
        }

        if (MinimumCollapsedHeightDip <= 0 || MinimumCollapsedHeightDip > PreferredExpandedHeightDipAt600)
        {
            throw new ArgumentOutOfRangeException(nameof(MinimumCollapsedHeightDip));
        }

        if (MaximumRecommendedExpandedHeightDipAt600 < PreferredExpandedHeightDipAt600)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumRecommendedExpandedHeightDipAt600));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(OverflowStrategy);
        ArgumentException.ThrowIfNullOrWhiteSpace(CompactnessRationale);
        return this;
    }

    public double ResolveDesiredHeight(
        bool collapsed,
        WidgetResponsiveMode mode,
        double measuredExpandedHeightDip)
    {
        Validate();

        if (collapsed)
        {
            return MinimumCollapsedHeightDip;
        }

        if (double.IsNaN(measuredExpandedHeightDip) ||
            double.IsInfinity(measuredExpandedHeightDip) ||
            measuredExpandedHeightDip <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(measuredExpandedHeightDip));
        }

        if (mode != WidgetResponsiveMode.Baseline &&
            measuredExpandedHeightDip > MaximumRecommendedExpandedHeightDipAt600)
        {
            throw new InvalidOperationException(
                "Wide layouts must preserve or reduce Widget height for the same content. Width-driven height inflation is not allowed.");
        }

        return measuredExpandedHeightDip;
    }
}
