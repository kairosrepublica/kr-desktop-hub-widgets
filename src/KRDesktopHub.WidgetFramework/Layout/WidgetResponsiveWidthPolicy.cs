namespace KRDesktopHub.WidgetFramework.Layout;

public static class WidgetResponsiveWidthPolicy
{
    public const double MinimumSupportedWidthDip = 600;
    public const double WideBreakpointDip = 720;
    public const double ExtraWideBreakpointDip = 900;

    public static WidgetResponsiveMode Resolve(double hostWidthDip)
    {
        if (double.IsNaN(hostWidthDip) || double.IsInfinity(hostWidthDip))
        {
            throw new ArgumentOutOfRangeException(nameof(hostWidthDip), hostWidthDip, "Host width must be a finite number.");
        }

        if (hostWidthDip < MinimumSupportedWidthDip)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hostWidthDip),
                hostWidthDip,
                $"Widgets must not assume widths below {MinimumSupportedWidthDip} device-independent pixels.");
        }

        if (hostWidthDip >= ExtraWideBreakpointDip)
        {
            return WidgetResponsiveMode.ExtraWide;
        }

        if (hostWidthDip >= WideBreakpointDip)
        {
            return WidgetResponsiveMode.Wide;
        }

        return WidgetResponsiveMode.Baseline;
    }
}
