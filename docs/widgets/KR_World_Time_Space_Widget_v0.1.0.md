# KR World Time-Space Widget v0.1.0

## Scope

First production Widget implemented on top of `KRDesktopHub.WidgetFramework Interactive WidgetFrame v0.2.1`.

## Implemented behavior

```text
stable widget id: kr.world-time-space
600-DIP baseline: four city cards per row
default full-frame height: 220 DIP
wide mode: five city cards per row
extra-wide mode: six city cards per row
maximum visible cities: 21
Local city: protected and non-removable
secondary actions: right-click Add city... and Remove city
chooser: floating WPF Popup above the Widget surface
time-space slider: -24 to +24 hours, 0.5-hour increments
holiday indicator: offline baseline pack interface with explicit provenance note
height: grows and shrinks as visible rows change
self-close: routed through WidgetFrame RequestCloseSelf()
```

## State boundary

The Widget owns a Widget-local `IWorldTimeSpaceStateStore` abstraction. PreviewShell uses an in-memory implementation to prove persistence across remount. Final CoreHost integration must bridge this abstraction to the governed CoreHost Widget state store before an externally meaningful production Release.

## Holiday pack boundary

The embedded `2026.v1` holiday data is an offline fixed-date baseline for UI, package and installation validation. It is intentionally not represented as a complete statutory-holiday authority pack. Annual provenance review is required before public production Release.

## Installation boundary

The Widget can be built and packaged as:

```text
kr.world-time-space-0.1.0.krwidget.zip
```

The package may be tested through CoreHost Widget Management after the thin external surface adapter checkpoint. Do not claim final CoreHost visual mounting until that host checkpoint passes.
