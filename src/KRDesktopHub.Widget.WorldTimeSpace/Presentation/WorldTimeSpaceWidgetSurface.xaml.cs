using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using KRDesktopHub.Widget.WorldTimeSpace.Domain;
using KRDesktopHub.WidgetFramework.Contracts;
using KRDesktopHub.WidgetFramework.Layout;
using KRDesktopHub.WidgetFramework.Presentation;

namespace KRDesktopHub.Widget.WorldTimeSpace.Presentation;

public partial class WorldTimeSpaceWidgetSurface : WidgetContentSurfaceBase
{
    private readonly WorldTimeSpaceModel _model;
    private readonly IWorldTimeSpaceClock _clock;
    private readonly WorldTimeSpaceHolidayPack _holidayPack;
    private readonly DispatcherTimer _timer;
    private bool _initialized;

    public WorldTimeSpaceWidgetSurface(
        WidgetSurfaceMountContext mountContext,
        IWorldTimeSpaceStateStore stateStore,
        IWorldTimeSpaceClock clock,
        WorldTimeSpaceHolidayPack holidayPack)
        : base(
            mountContext,
            new WidgetHeightBudget(
                PreferredExpandedHeightDipAt600: WorldTimeSpaceLayoutPolicy.DefaultContentHeightDip,
                MinimumCollapsedHeightDip: 1,
                MaximumRecommendedExpandedHeightDipAt600: WorldTimeSpaceLayoutPolicy.ResolveContentHeightDip(
                    WorldTimeSpaceModel.MaximumVisibleCities,
                    WidgetResponsiveMode.Baseline),
                WideLayoutHeightBehavior: WidgetWideHeightBehavior.PreserveOrReduce,
                OverflowStrategy: "CoreHost host-level scrolling",
                CompactnessRationale: "Four baseline city cards per row and adaptive rows preserve screen space."))
    {
        _model = new WorldTimeSpaceModel(stateStore ?? throw new ArgumentNullException(nameof(stateStore)));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _holidayPack = holidayPack ?? throw new ArgumentNullException(nameof(holidayPack));
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) =>
        {
            if (Math.Abs(TimeShiftSlider.Value) < 0.01)
            {
                RefreshCards();
            }
        };
        Loaded += (_, _) => _timer.Start();
        Unloaded += (_, _) => _timer.Stop();
        SurfaceRoot.ContextMenu = BuildSurfaceContextMenu();
        _initialized = true;
        InitializeSurface();
        RefreshView();
    }

    internal int VisibleCityCount => _model.VisibleCityIds.Count;

    internal int GridColumns => WorldTimeSpaceLayoutPolicy.ResolveColumns(ResponsiveMode);

    internal bool IsCityVisible(string cityId) =>
        _model.VisibleCityIds.Contains(cityId, StringComparer.OrdinalIgnoreCase);

    internal bool AddCityForTesting(string cityId) => AddCity(cityId);

    internal bool RemoveCityForTesting(string cityId) => RemoveCity(cityId);

    protected override double MeasureExpandedDesiredHeightDip() =>
        WorldTimeSpaceLayoutPolicy.ResolveContentHeightDip(_model.VisibleCityIds.Count, ResponsiveMode);

    protected override void OnResponsiveModeChanged(
        WidgetResponsiveMode previousMode,
        WidgetResponsiveMode nextMode)
    {
        RefreshView();
    }

    private DateTimeOffset SimulatedUtcNow =>
        _clock.UtcNow.AddHours(TimeShiftSlider.Value);

    private void RefreshView()
    {
        if (!_initialized)
        {
            return;
        }

        OffsetLabel.Text = Math.Abs(TimeShiftSlider.Value) < 0.01
            ? "Now"
            : $"{TimeShiftSlider.Value:+0.#;-0.#}h";
        RefreshCards();
        RefreshChooser();
    }

    private void RefreshCards()
    {
        var instant = SimulatedUtcNow;
        var localCity = WorldTimeSpaceCityRegistry.GetRequired(WorldTimeSpaceCityRegistry.LocalCityId);
        var localTime = WorldTimeSpaceTimeZoneResolver.Convert(instant, localCity);
        LocalClockText.Text = $"{TimeZoneInfo.Local.Id} · {localTime:HH:mm}";

        var columns = GridColumns;
        CityGrid.Children.Clear();
        CityGrid.RowDefinitions.Clear();
        CityGrid.ColumnDefinitions.Clear();
        for (var column = 0; column < columns; column++)
        {
            CityGrid.ColumnDefinitions.Add(new ColumnDefinition());
        }

        var cards = _model.VisibleCities.Select(city => CreateCard(city, instant)).ToArray();
        var rows = Math.Max(2, (int)Math.Ceiling(cards.Length / (double)columns));
        for (var row = 0; row < rows; row++)
        {
            CityGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(43) });
        }

        for (var index = 0; index < cards.Length; index++)
        {
            var card = BuildCard(cards[index]);
            Grid.SetColumn(card, index % columns);
            Grid.SetRow(card, index / columns);
            card.Margin = new Thickness(
                left: index % columns == 0 ? 0 : 3,
                top: index / columns == 0 ? 0 : 3,
                right: index % columns == columns - 1 ? 0 : 3,
                bottom: index / columns == rows - 1 ? 0 : 3);
            CityGrid.Children.Add(card);
        }

        Height = MeasureExpandedDesiredHeightDip();
        RefreshDesiredHeight();
    }

    private WorldTimeSpaceCityCard CreateCard(WorldTimeSpaceCity city, DateTimeOffset instant)
    {
        var local = WorldTimeSpaceTimeZoneResolver.Convert(instant, city);
        var zone = WorldTimeSpaceTimeZoneResolver.Resolve(city);
        var zoneLabel = zone.IsDaylightSavingTime(local.DateTime)
            ? zone.DaylightName
            : zone.StandardName;
        return new WorldTimeSpaceCityCard(
            city.Id,
            city.DisplayName,
            local.ToString("HH:mm", CultureInfo.InvariantCulture),
            local.ToString("ddd dd/MM", CultureInfo.InvariantCulture),
            zoneLabel,
            _holidayPack.IsHoliday(instant, city),
            city.IsProtected);
    }

    private Border BuildCard(WorldTimeSpaceCityCard card)
    {
        var border = new Border
        {
            Padding = new Thickness(5, 4, 5, 4),
            Background = card.IsProtected
                ? new SolidColorBrush(Color.FromRgb(245, 247, 250))
                : Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(216, 222, 231)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Tag = card.CityId
        };
        border.ContextMenu = BuildCardContextMenu(card);

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var name = new TextBlock
        {
            Text = card.DisplayName,
            FontSize = 9,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(Color.FromRgb(100, 113, 128)),
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        var badge = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            Padding = new Thickness(4, 1, 4, 1),
            Background = card.IsHoliday
                ? new SolidColorBrush(Color.FromRgb(255, 240, 238))
                : new SolidColorBrush(Color.FromRgb(238, 242, 246)),
            BorderBrush = card.IsHoliday
                ? new SolidColorBrush(Color.FromRgb(241, 182, 175))
                : new SolidColorBrush(Color.FromRgb(216, 222, 231)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(7),
            Child = new TextBlock
            {
                Text = card.IsHoliday ? "HOL" : "—",
                FontSize = 7,
                FontWeight = FontWeights.Bold,
                Foreground = card.IsHoliday
                    ? new SolidColorBrush(Color.FromRgb(180, 35, 24))
                    : new SolidColorBrush(Color.FromRgb(135, 147, 161))
            }
        };
        var header = new Grid();
        header.Children.Add(name);
        header.Children.Add(badge);
        grid.Children.Add(header);

        var time = new TextBlock
        {
            Text = card.TimeText,
            Margin = new Thickness(0, 1, 0, 0),
            FontSize = 16,
            FontWeight = FontWeights.Bold,
            Foreground = new SolidColorBrush(Color.FromRgb(24, 33, 43))
        };
        Grid.SetRow(time, 1);
        grid.Children.Add(time);

        var footer = new DockPanel { LastChildFill = true };
        footer.Children.Add(new TextBlock
        {
            Text = card.DateText,
            FontSize = 8,
            Foreground = new SolidColorBrush(Color.FromRgb(135, 147, 161))
        });
        var zone = new TextBlock
        {
            Text = card.ZoneText,
            HorizontalAlignment = HorizontalAlignment.Right,
            TextAlignment = TextAlignment.Right,
            FontSize = 8,
            Foreground = new SolidColorBrush(Color.FromRgb(135, 147, 161)),
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        DockPanel.SetDock(zone, Dock.Right);
        footer.Children.Add(zone);
        Grid.SetRow(footer, 2);
        grid.Children.Add(footer);
        border.Child = grid;
        return border;
    }

    private ContextMenu BuildCardContextMenu(WorldTimeSpaceCityCard card)
    {
        var menu = new ContextMenu();
        var add = new MenuItem { Header = "Add city..." };
        add.Click += (_, _) => OpenChooser();
        menu.Items.Add(add);
        var remove = new MenuItem
        {
            Header = "Remove city",
            IsEnabled = !card.IsProtected
        };
        remove.Click += (_, _) => RemoveCity(card.CityId);
        menu.Items.Add(remove);
        return menu;
    }

    private ContextMenu BuildSurfaceContextMenu()
    {
        var menu = new ContextMenu();
        var add = new MenuItem { Header = "Add city..." };
        add.Click += (_, _) => OpenChooser();
        menu.Items.Add(add);
        return menu;
    }

    private void OpenChooser()
    {
        RefreshChooser();
        AddCityPopup.IsOpen = true;
        ChooserSearchBox.Focus();
    }

    private void RefreshChooser()
    {
        if (!_initialized)
        {
            return;
        }

        var query = ChooserSearchBox.Text.Trim();
        var options = _model.AvailableCities
            .Where(city => string.IsNullOrWhiteSpace(query) ||
                city.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                city.IanaTimeZoneId.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        AvailableCitiesList.ItemsSource = options;
        ChooserLimitText.Text = _model.VisibleCityIds.Count >= WorldTimeSpaceModel.MaximumVisibleCities
            ? $"Maximum reached: {_model.VisibleCityIds.Count} / {WorldTimeSpaceModel.MaximumVisibleCities} cities"
            : $"{_model.VisibleCityIds.Count} / {WorldTimeSpaceModel.MaximumVisibleCities} cities";
    }

    private bool AddCity(string cityId)
    {
        var changed = _model.AddCity(cityId);
        if (changed)
        {
            RefreshView();
        }

        return changed;
    }

    private bool RemoveCity(string cityId)
    {
        var changed = _model.RemoveCity(cityId);
        if (changed)
        {
            RefreshView();
        }

        return changed;
    }

    private void AddSelectedCityButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (AvailableCitiesList.SelectedItem is WorldTimeSpaceCity city && AddCity(city.Id))
        {
            AddCityPopup.IsOpen = false;
        }
    }

    private void AvailableCitiesList_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        AddSelectedCityButton_OnClick(sender, e);
    }

    private void CloseChooserButton_OnClick(object sender, RoutedEventArgs e)
    {
        AddCityPopup.IsOpen = false;
    }

    private void ChooserSearchBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshChooser();
    }

    private void TimeShiftSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        RefreshView();
    }

    private void NowButton_OnClick(object sender, RoutedEventArgs e)
    {
        TimeShiftSlider.Value = 0;
        RefreshView();
    }
}
