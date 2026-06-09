# KRDesktopHub.WidgetFramework Foundation v0.1.0

## Status

```text
FOUNDATION_SOURCE_GENERATED
WINDOWS_BUILD_PENDING
OWNER_PREVIEW_ACCEPTANCE_PENDING
COREHOST_INTEGRATION_DEFERRED
```

## Purpose

The framework provides reusable, immutable Widget-content infrastructure while keeping CoreHost and business Widgets separated.

## Delivered source surfaces

```text
Contracts/IWidgetContentSurfaceFactory.cs
Contracts/IWidgetDesiredHeightSink.cs
Contracts/WidgetSurfaceMountContext.cs
Layout/WidgetResponsiveMode.cs
Layout/WidgetResponsiveWidthPolicy.cs
Layout/WidgetWideHeightBehavior.cs
Layout/WidgetHeightBudget.cs
Presentation/WidgetContentSurfaceBase.cs
Presentation/WidgetThemeTokens.cs
```

## Width bands

```text
baseline:
600–719 device-independent pixels

wide:
720–899 device-independent pixels

extra-wide:
900 device-independent pixels and above
```

The bands are default framework starting points. A production Widget may justify its own content-driven breakpoint policy without assuming widths below 600 device-independent pixels.

## Height rule

A Widget may change its own desired internal height.

A Widget must never resize the CoreHost outer popup.

Wider layouts must preserve or reduce the Widget height for the same content. Width-driven height inflation is rejected by policy validation.

## PreviewShell rule

The PreviewShell simulates a fixed CoreHost viewport and mounts a Widget-content surface factory. It is a local development fixture only.

## Non-goals

The foundation does not:

```text
copy CoreHost code
implement CoreHost package loading
own the Windows tray icon
implement business logic
implement World Time-Space
implement Trading Clock
claim Windows runtime acceptance
```
