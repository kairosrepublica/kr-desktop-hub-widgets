# KR Desktop Hub Widgets

Independent production-Widget repository candidate for KR Desktop Hub.

## Current framework checkpoint

```text
KRDesktopHub.WidgetFramework v0.2.1
```

The shared framework now includes a reusable `WidgetFrame` for Widget-level card behavior:

```text
collapsible content
self-close request broker
adaptive full-frame height reporting
responsive-width forwarding
fixed CoreHost outer-popup boundary
PreviewShell interaction replay
```

## Boundary

CoreHost owns the outer popup, host-level scrolling, installed-package management, persistent Widget inventory and tray-icon arbitration.

`KRDesktopHub.WidgetFramework` owns reusable Widget-level frame behavior and content mounting. A close button submits `RequestCloseSelf()` through a mount-scoped sink. The mounted Widget can close only itself. It cannot target another Widget, uninstall a package directly or close the CoreHost process.

## Shared-framework rule

Production Widgets may share only versioned, immutable framework infrastructure:

```text
KRDesktopHub.WidgetFramework
released KRDesktopHub.Contracts
released KRDesktopHub.WidgetSdk
```

Production Widgets must not import one another or share mutable runtime state, settings, domain models, packages or release checkpoints.

## Pinned upstream

```text
CoreHost release:
v2.0.0

CoreHost delivered commit:
0f880565dd96a59a443beb450f16a680015605f8
```

## Windows validation

```text
dotnet build KRDesktopHub.Widgets.sln -c Release
dotnet run --project tests/KRDesktopHub.WidgetFramework.PolicyTests/KRDesktopHub.WidgetFramework.PolicyTests.csproj -c Release
python tools/validate_framework.py
```

## PreviewShell

```text
dotnet run --project src/KRDesktopHub.WidgetFramework.PreviewShell/KRDesktopHub.WidgetFramework.PreviewShell.csproj -c Release
```

Use the frame header buttons to test collapse, expand and self-close request behavior. Use `Mount Sample Widget` to remount after a self-close request.

Generated candidate: 2026-06-09T16:42:11+03:00

## Single-file Widget developer entry point

Future AI co-coders should begin with:

```text
docs/framework/KRDesktopHub_WidgetFrame_Widget_Developer_Handbook_v1.0.md
```

The handbook integrates the pinned CoreHost `v2.0.0` Widget-facing contracts, the shared `WidgetFrame v0.2.1` API, package rules, capability governance, PreviewShell replay and deferred CoreHost thin-adapter boundary.
## Widget 01 — KR World Time-Space

`KR World Time-Space v0.1.0` is the first isolated production Widget project built on the shared WidgetFrame. The project includes source, domain tests, PreviewShell replay, a canonical snake_case manifest, package tooling and an explicit CoreHost installation-acceptance gate.

The externally meaningful production Release remains blocked until CoreHost's thin external-package surface adapter and governed state-store bridge pass Owner-machine installation acceptance.
