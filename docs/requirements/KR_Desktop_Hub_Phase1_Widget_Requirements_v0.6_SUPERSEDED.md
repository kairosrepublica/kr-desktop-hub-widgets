# KR Desktop Hub Phase 1 Widget Requirements v0.6

## Status

```text
Supersedes:
KR_Desktop_Hub_Phase1_Widget_Requirements_v0.5.md

Change:
Owner-directed shared Widget-content framework dependency is now explicit.
```

## 1. Phase 1 Widgets

```text
KR World Time-Space
KR Trading Clock
```

They remain separate production Widgets.

## 2. Shared framework rule

Both Widgets may depend on:

```text
KRDesktopHub.WidgetFramework
released KRDesktopHub.Contracts
released KRDesktopHub.WidgetSdk
```

`KRDesktopHub.WidgetFramework` may contain only reusable UI-content infrastructure, immutable visual tokens, layout rules and adapters.

It must not contain:

```text
World Time-Space domain logic
Trading Clock domain logic
shared mutable runtime state
shared Widget settings
shared Widget state storage
shared domain data models
```

The two production Widgets must not import one another.

## 3. Common responsive-width rule

```text
default width:
600 device-independent pixels

minimum width:
600 device-independent pixels

primary functionality baseline:
600 device-independent pixels
```

Both Widgets must prepare at least one reviewed layout above 600 device-independent pixels.

Above 600 device-independent pixels, use horizontal space to reduce wrapping or vertical rows. Preserve or reduce height.

## 4. Common compact-height rule

Minimize vertical height while preserving readability, interaction clarity, accessibility and complete functionality.

Neither Widget may resize the CoreHost outer popup.

## 5. KR World Time-Space

```text
widget id:
kr.world-time-space

preferred expanded height at 600 device-independent pixels:
220

minimum collapsed height:
44

default visible capacity:
8 city-card slots

default layout:
4 cards per row, 2 rows

maximum cities:
21
```

City cards show city, time, weekday and date, time-zone abbreviation and statutory-holiday badge.

Root context menu:

```text
Add city...
```

Removable city-card context menu:

```text
Add city...
Remove city
```

`Local` cannot be removed.

## 6. KR Trading Clock

```text
widget id:
kr.trading-clock

preferred expanded height at 600 device-independent pixels:
500

minimum collapsed height:
44
```

Trading Clock owns market-session logic and requests approved tray states through the CoreHost broker. It never owns the Windows tray icon and never submits arbitrary icon-file paths.

## 7. Package rule

Internal installation package:

```text
.krwidget.zip
```

Final runtime installation, mounting and tray-state replay remain subject to the later CoreHost integration checkpoint.
