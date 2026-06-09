# KR Desktop Hub Widgets Repository Architecture v1.2

## Ownership boundary

```text
CoreHost:
outer popup
host-level scrolling
persistent Widget inventory
package installer
tray icon
tray-state arbitration
final runtime surface registration

KRDesktopHub.WidgetFramework:
Widget-level card frame
collapse and expand behavior
capability-scoped self-close contract
adaptive full-frame height reporting
content-surface contract
responsive-width policy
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

## Interaction boundary

`WidgetFrame` may immediately update its visual collapse state for responsive feedback. It must also send the requested collapsed state through the mount-scoped `IWidgetSelfActionSink` so CoreHost can persist the accepted state later.

`WidgetFrame` may request only its own close action through `IWidgetSelfActionSink.RequestCloseSelf()`. The sink is bound at mount time and exposes no arbitrary target Widget identifier. CoreHost persists the accepted hide, disable or inventory-state transition. A Widget cannot close another Widget and cannot close CoreHost.

## Isolation

Both production Widgets may consume versioned `KRDesktopHub.WidgetFramework`. They may not import each other or share mutable business state.
