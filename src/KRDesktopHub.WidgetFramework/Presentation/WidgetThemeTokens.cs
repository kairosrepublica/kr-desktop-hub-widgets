using System.Windows.Media;

namespace KRDesktopHub.WidgetFramework.Presentation;

public static class WidgetThemeTokens
{
    public static class Spacing
    {
        public const double XSmall = 4;
        public const double Small = 8;
        public const double Medium = 12;
        public const double Large = 16;
    }

    public static class Radius
    {
        public const double Small = 6;
        public const double Medium = 10;
    }

    public static class Typography
    {
        public const double Caption = 11;
        public const double Body = 13;
        public const double Emphasis = 14;
        public const double Metric = 20;
    }

    public static class Palette
    {
        public static Color Surface => Color.FromRgb(255, 255, 255);
        public static Color Border => Color.FromRgb(218, 222, 229);
        public static Color TextPrimary => Color.FromRgb(31, 35, 41);
        public static Color TextSecondary => Color.FromRgb(101, 108, 118);
        public static Color Positive => Color.FromRgb(31, 137, 79);
        public static Color Neutral => Color.FromRgb(134, 142, 153);
        public static Color TemporalReference => Color.FromRgb(211, 118, 33);
        public static Color Warning => Color.FromRgb(188, 59, 59);
    }
}
