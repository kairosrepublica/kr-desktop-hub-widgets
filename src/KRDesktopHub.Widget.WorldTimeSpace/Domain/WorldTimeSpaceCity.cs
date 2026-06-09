namespace KRDesktopHub.Widget.WorldTimeSpace.Domain;

public sealed record WorldTimeSpaceCity(
    string Id,
    string DisplayName,
    string IanaTimeZoneId,
    string WindowsTimeZoneId,
    bool IsProtected = false)
{
    public string ChooserLabel => $"{DisplayName} · {IanaTimeZoneId}";
}
