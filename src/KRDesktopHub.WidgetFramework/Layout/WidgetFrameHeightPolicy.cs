namespace KRDesktopHub.WidgetFramework.Layout;

public static class WidgetFrameHeightPolicy
{
    public static double Resolve(
        bool collapsed,
        double frameHeaderHeightDip,
        double contentDesiredHeightDip)
    {
        ValidateFinitePositive(frameHeaderHeightDip, nameof(frameHeaderHeightDip));

        if (collapsed)
        {
            return frameHeaderHeightDip;
        }

        ValidateFinitePositive(contentDesiredHeightDip, nameof(contentDesiredHeightDip));
        return frameHeaderHeightDip + contentDesiredHeightDip;
    }

    private static void ValidateFinitePositive(double value, string parameterName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "Height must be a finite positive number.");
        }
    }
}
