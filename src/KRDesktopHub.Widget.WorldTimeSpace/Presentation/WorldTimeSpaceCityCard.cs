namespace KRDesktopHub.Widget.WorldTimeSpace.Presentation;

public sealed record WorldTimeSpaceCityCard(
    string CityId,
    string DisplayName,
    string TimeText,
    string DateText,
    string ZoneText,
    bool IsHoliday,
    bool IsProtected);
