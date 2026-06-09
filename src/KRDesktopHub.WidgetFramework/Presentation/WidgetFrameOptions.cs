namespace KRDesktopHub.WidgetFramework.Presentation;

public sealed record WidgetFrameOptions(
    string Title,
    string? Subtitle,
    double HeaderHeightDip = 44,
    bool CanCollapse = true,
    bool CanClose = true)
{
    public WidgetFrameOptions Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Title);

        if (double.IsNaN(HeaderHeightDip) ||
            double.IsInfinity(HeaderHeightDip) ||
            HeaderHeightDip < 32)
        {
            throw new ArgumentOutOfRangeException(
                nameof(HeaderHeightDip),
                HeaderHeightDip,
                "Widget frame header height must be a finite number of at least 32 device-independent pixels.");
        }

        return this;
    }
}
