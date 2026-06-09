using KRDesktopHub.WidgetFramework.Layout;
using KRDesktopHub.WidgetFramework.Presentation;

namespace KRDesktopHub.WidgetFramework.PolicyTests;

internal static class Program
{
    private static int Main()
    {
        var tests = new (string Name, Action Run)[]
        {
            ("600 DIP resolves baseline", () => AssertEqual(WidgetResponsiveMode.Baseline, WidgetResponsiveWidthPolicy.Resolve(600))),
            ("719 DIP resolves baseline", () => AssertEqual(WidgetResponsiveMode.Baseline, WidgetResponsiveWidthPolicy.Resolve(719))),
            ("720 DIP resolves wide", () => AssertEqual(WidgetResponsiveMode.Wide, WidgetResponsiveWidthPolicy.Resolve(720))),
            ("899 DIP resolves wide", () => AssertEqual(WidgetResponsiveMode.Wide, WidgetResponsiveWidthPolicy.Resolve(899))),
            ("900 DIP resolves extra-wide", () => AssertEqual(WidgetResponsiveMode.ExtraWide, WidgetResponsiveWidthPolicy.Resolve(900))),
            ("Below minimum width is rejected", () => AssertThrows<ArgumentOutOfRangeException>(() => WidgetResponsiveWidthPolicy.Resolve(599))),
            ("NaN width is rejected", () => AssertThrows<ArgumentOutOfRangeException>(() => WidgetResponsiveWidthPolicy.Resolve(double.NaN))),
            ("Infinite width is rejected", () => AssertThrows<ArgumentOutOfRangeException>(() => WidgetResponsiveWidthPolicy.Resolve(double.PositiveInfinity))),
            ("Collapsed content height resolves minimum", TestCollapsedContentHeight),
            ("Wide content-height inflation is rejected", TestWideHeightInflationRejected),
            ("Reduce mode content-height inflation is rejected", TestReduceModeHeightInflationRejected),
            ("Wide content-height reduction is accepted", TestWideHeightReductionAccepted),
            ("Collapsed full frame reports header only", TestCollapsedFrameHeight),
            ("Expanded full frame includes header and content", TestExpandedFrameHeight),
            ("Expanded full frame rejects zero content height", TestExpandedFrameRejectsZeroContentHeight),
            ("Expanded full frame can shrink with content", TestExpandedFrameCanShrink),
            ("Frame options reject too-small header", TestFrameOptionsRejectSmallHeader),
            ("Frame options accept normal header", TestFrameOptionsAcceptNormalHeader)
        };

        foreach (var test in tests)
        {
            try
            {
                test.Run();
                Console.WriteLine($"PASS: {test.Name}");
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine($"FAIL: {test.Name}: {exception.Message}");
                return 1;
            }
        }

        Console.WriteLine("ALL POLICY TESTS PASS");
        return 0;
    }

    private static void TestCollapsedContentHeight()
    {
        var budget = CreateBudget();
        AssertEqual(44d, budget.ResolveDesiredHeight(true, WidgetResponsiveMode.Baseline, 220));
    }

    private static void TestWideHeightInflationRejected()
    {
        var budget = CreateBudget();
        AssertThrows<InvalidOperationException>(() => budget.ResolveDesiredHeight(false, WidgetResponsiveMode.Wide, 221));
    }

    private static void TestReduceModeHeightInflationRejected()
    {
        var budget = new WidgetHeightBudget(
            PreferredExpandedHeightDipAt600: 220,
            MinimumCollapsedHeightDip: 44,
            MaximumRecommendedExpandedHeightDipAt600: 220,
            WideLayoutHeightBehavior: WidgetWideHeightBehavior.Reduce,
            OverflowStrategy: "CoreHost host-level scrolling",
            CompactnessRationale: "Fixture");
        AssertThrows<InvalidOperationException>(() => budget.ResolveDesiredHeight(false, WidgetResponsiveMode.Wide, 221));
    }

    private static void TestWideHeightReductionAccepted()
    {
        var budget = CreateBudget();
        AssertEqual(210d, budget.ResolveDesiredHeight(false, WidgetResponsiveMode.Wide, 210));
    }

    private static void TestCollapsedFrameHeight()
    {
        AssertEqual(44d, WidgetFrameHeightPolicy.Resolve(true, 44, 150));
    }

    private static void TestExpandedFrameHeight()
    {
        AssertEqual(194d, WidgetFrameHeightPolicy.Resolve(false, 44, 150));
    }

    private static void TestExpandedFrameRejectsZeroContentHeight()
    {
        AssertThrows<ArgumentOutOfRangeException>(() => WidgetFrameHeightPolicy.Resolve(false, 44, 0));
    }

    private static void TestExpandedFrameCanShrink()
    {
        AssertEqual(144d, WidgetFrameHeightPolicy.Resolve(false, 44, 100));
    }

    private static void TestFrameOptionsRejectSmallHeader()
    {
        AssertThrows<ArgumentOutOfRangeException>(() => new WidgetFrameOptions("Fixture", null, HeaderHeightDip: 20).Validate());
    }

    private static void TestFrameOptionsAcceptNormalHeader()
    {
        var options = new WidgetFrameOptions("Fixture", "Subtitle").Validate();
        AssertEqual(44d, options.HeaderHeightDip);
    }

    private static WidgetHeightBudget CreateBudget()
    {
        return new WidgetHeightBudget(
            PreferredExpandedHeightDipAt600: 220,
            MinimumCollapsedHeightDip: 44,
            MaximumRecommendedExpandedHeightDipAt600: 220,
            WideLayoutHeightBehavior: WidgetWideHeightBehavior.PreserveOrReduce,
            OverflowStrategy: "CoreHost host-level scrolling",
            CompactnessRationale: "Fixture");
    }

    private static void AssertEqual<T>(T expected, T actual)
        where T : notnull
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"Expected {expected}; actual {actual}.");
        }
    }

    private static void AssertThrows<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }
}
