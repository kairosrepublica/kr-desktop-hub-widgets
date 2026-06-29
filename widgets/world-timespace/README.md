# World Time-Space Widget

A compact world-clock surface for **KR Desktop Hub**.

![World Time-Space Widget map mode](../../docs/images/world-timespace-widget-0.4.7-map.png)

## Current version

```text
Widget: KR World Time-Space
Version: 0.4.7
Preferred expanded height: 286 DIP
```

## Features

- Map mode and city-list mode.
- Double-click the `World Time-Space` title to switch modes.
- Real-time city clocks.
- Solar-geometry day/night overlay.
- Curated global city set.
- No direct `HttpClient`; holiday data goes through host `network.read`.

## Important layout constants

```text
MapPanelTopMarginDip = 6.0
MapPanelHeightDip = 221.0
MapArtworkHeightDip = 230.0
Root bottom padding = 2 DIP
```

Map labels follow Scheme1I:

```text
HCMC dx=-44, dy=34
HKG  dx=-34, dy=-28
TYO  dx=-18, dy=-20
SYD  dx=-18, dy=-18
```

## Build

```powershell
python .\BUILD_TIMESPACE_WIDGET_0_4_7.py
```
