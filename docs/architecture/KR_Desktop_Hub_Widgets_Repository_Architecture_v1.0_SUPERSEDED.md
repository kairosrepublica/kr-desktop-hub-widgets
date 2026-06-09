# KR Desktop Hub Widgets Repository Architecture v1.0

## Purpose

This repository is the independent home of production Widgets and the shared Widget-content framework.

## Ownership boundary

```text
CoreHost:
outer popup
host-level scrolling
host-owned card chrome
Widget Management
package installer
tray icon
tray-state arbitration

KRDesktopHub.WidgetFramework:
Widget-content surface contract
responsive-width policy
compact-height policy
immutable visual tokens
PreviewShell mounting contract

Production Widget:
its own content UI
its own domain logic
its own settings
its own state
its own tests
its own package
its own release
```

## Shared-framework exception

The original strict isolation rule is preserved at the business-logic layer.

Both production Widgets may consume `KRDesktopHub.WidgetFramework` because it is a versioned infrastructure dependency with no shared mutable runtime state and no single-Widget domain logic.

A production Widget must not import source code, styles, settings, state, domain models or test fixtures from another production Widget.

## Deferred host adapter

CoreHost `v2.0.0` already owns the outer visual container. Final package installation and runtime mounting still require a thin adapter that loads an approved external Widget-content surface factory and registers it into the existing host registry.

This adapter belongs to a later CoreHost maintenance checkpoint. It is not reimplemented here.
