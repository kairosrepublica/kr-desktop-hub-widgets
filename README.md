# KR Desktop Hub Widgets

A public widget collection for **KR Desktop Hub**.

This repository stores standalone widget modules, source snapshots, build scripts, screenshots, and public-facing documentation for the KR Desktop Hub widget ecosystem.

## Featured widget: World Time-Space 0.4.7

**World Time-Space** is a compact global-time widget with two display modes:

- **Map mode** — a curated world map with city labels and a live day/night overlay.
- **City-list mode** — compact city cards for fast time scanning.

Switch modes by double-clicking the **World Time-Space** title.

![World Time-Space Widget 0.4.7](docs/images/world-timespace-widget-0.4.7-map.png)

## Current published module

| Widget | Version | Path | Notes |
|---|---:|---|---|
| World Time-Space | 0.4.7 | `widgets/world-timespace/` | Map/list mode, 286-DIP compact height, centered map crop, single bottom border |

## Build World Time-Space

```powershell
cd .\widgets\world-timespace
python .\BUILD_TIMESPACE_WIDGET_0_4_7.py
```

Expected output:

```text
KR_World_TimeSpace_Widget_0.4.7.krwidget.zip
TIMESPACE_WIDGET_0_4_7_BUILD_REPORT.json
```

## Default cities

```text
Local
Los Angeles
New York
Buenos Aires
Lisbon
Johannesburg
Istanbul
Dubai
Ho Chi Minh City
Hong Kong
Tokyo
Sydney
```

## Repository layout

```text
docs/images/world-timespace-widget-0.4.7-map.png
widgets/world-timespace/
```

This repository is a public timestamped engineering record for KR Desktop Hub widget development.
