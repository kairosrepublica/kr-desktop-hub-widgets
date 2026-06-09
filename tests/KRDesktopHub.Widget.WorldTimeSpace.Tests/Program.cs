using KRDesktopHub.Widget.WorldTimeSpace.Domain;
using KRDesktopHub.WidgetFramework.Layout;

var tests = new List<(string Name, Action Run)>
{
    ("Stable Widget city registry identity", TestRegistry),
    ("Local city remains protected", TestLocalProtection),
    ("Duplicate city is rejected", TestDuplicateRejection),
    ("Maximum 21 cities is enforced", TestMaximumCities),
    ("State store persists city selection", TestStatePersistence),
    ("Baseline layout uses four columns", () => Require(WorldTimeSpaceLayoutPolicy.ResolveColumns(WidgetResponsiveMode.Baseline) == 4)),
    ("Wide layout uses five columns", () => Require(WorldTimeSpaceLayoutPolicy.ResolveColumns(WidgetResponsiveMode.Wide) == 5)),
    ("Extra-wide layout uses six columns", () => Require(WorldTimeSpaceLayoutPolicy.ResolveColumns(WidgetResponsiveMode.ExtraWide) == 6)),
    ("Default content height maps to 220 full-frame DIP", () => Require(Math.Abs(WorldTimeSpaceLayoutPolicy.DefaultContentHeightDip + WorldTimeSpaceLayoutPolicy.FrameHeaderHeightDip - 220) < 0.1)),
    ("Ninth baseline city grows by one row", () => Require(Math.Abs(WorldTimeSpaceLayoutPolicy.ResolveContentHeightDip(9, WidgetResponsiveMode.Baseline) - 224) < 0.1)),
    ("Wide layout does not inflate equivalent content", TestWideNoInflation),
    ("All registered time zones resolve", TestTimeZones),
    ("Holiday baseline pack loads with provenance note", TestHolidayPack),
};

foreach (var (name, run) in tests)
{
    run();
    Console.WriteLine($"PASS: {name}");
}

Console.WriteLine("ALL WORLD TIME-SPACE TESTS PASS");

static void TestRegistry()
{
    Require(WorldTimeSpaceCityRegistry.All.Count >= 25);
    Require(WorldTimeSpaceCityRegistry.GetRequired("local").IsProtected);
}

static void TestLocalProtection()
{
    var model = new WorldTimeSpaceModel(new InMemoryWorldTimeSpaceStateStore());
    Require(!model.RemoveCity("local"));
    Require(model.VisibleCityIds.Contains("local"));
}

static void TestDuplicateRejection()
{
    var model = new WorldTimeSpaceModel(new InMemoryWorldTimeSpaceStateStore());
    Require(!model.AddCity("lisbon"));
}

static void TestMaximumCities()
{
    var model = new WorldTimeSpaceModel(new InMemoryWorldTimeSpaceStateStore());
    foreach (var city in WorldTimeSpaceCityRegistry.All)
    {
        _ = model.AddCity(city.Id);
    }

    Require(model.VisibleCityIds.Count == WorldTimeSpaceModel.MaximumVisibleCities);
}

static void TestStatePersistence()
{
    var store = new InMemoryWorldTimeSpaceStateStore();
    var first = new WorldTimeSpaceModel(store);
    Require(first.AddCity("london"));
    var second = new WorldTimeSpaceModel(store);
    Require(second.VisibleCityIds.Contains("london"));
}

static void TestWideNoInflation()
{
    for (var cities = 1; cities <= WorldTimeSpaceModel.MaximumVisibleCities; cities++)
    {
        var baseline = WorldTimeSpaceLayoutPolicy.ResolveContentHeightDip(cities, WidgetResponsiveMode.Baseline);
        var wide = WorldTimeSpaceLayoutPolicy.ResolveContentHeightDip(cities, WidgetResponsiveMode.Wide);
        var extra = WorldTimeSpaceLayoutPolicy.ResolveContentHeightDip(cities, WidgetResponsiveMode.ExtraWide);
        Require(wide <= baseline);
        Require(extra <= wide);
    }
}

static void TestTimeZones()
{
    foreach (var city in WorldTimeSpaceCityRegistry.All)
    {
        _ = WorldTimeSpaceTimeZoneResolver.Resolve(city);
    }
}

static void TestHolidayPack()
{
    var pack = WorldTimeSpaceHolidayPack.LoadEmbedded2026Baseline();
    Require(pack.PackId.Contains("2026", StringComparison.Ordinal));
    Require(pack.CoverageNote.Contains("Annual", StringComparison.OrdinalIgnoreCase));
}

static void Require(bool condition)
{
    if (!condition)
    {
        throw new InvalidOperationException("World Time-Space test failed.");
    }
}
