# KRDesktopHub.WidgetFramework Interactive WidgetFrame v0.2.1

## Purpose

`WidgetFrame` is a reusable Widget-level card frame. It is not the CoreHost outer popup.

It standardizes:

```text
header rendering
collapse and expand behavior
self-close request behavior
adaptive full-frame height reporting
content-surface mounting
responsive-width forwarding
```

## Ownership

```text
WidgetFrame:
Widget-level chrome and interaction requests

CoreHost:
outer popup
host-level scrolling
persistent inventory
actual hide or disable decision
tray icon
```

## Collapse semantics

The frame collapses its content presenter with `Visibility.Collapsed`. The collapsed content therefore stops participating in the Windows Presentation Foundation layout pass. The frame reports only its header height.

## Close semantics

The frame calls:

```text
IWidgetSelfActionSink.RequestCloseSelf()
```

The action sink is bound to the currently mounted Widget. The Widget can request only its own close action. It receives no arbitrary target Widget identifier, cannot close another Widget and cannot close the CoreHost process. CoreHost persists the accepted inventory state.

## Adaptive-height semantics

Expanded frame height is:

```text
header height + adaptive content height
```

Collapsed frame height is:

```text
header height
```

The frame observes content-size changes and also accepts declared desired content height from the mounted content surface. Runtime measurement may increase or decrease, so dynamic content can expand and shrink. The outer CoreHost popup size remains unchanged.

## PreviewShell acceptance replay

```text
1. start PreviewShell
2. switch 600, 760 and 960 device-independent-pixel widths
3. click the Widget-frame collapse button
4. verify the body disappears and height reports header only
5. click expand
6. verify content returns and adaptive full-frame height is reported
7. click close
8. verify PreviewShell unmounts the frame
9. click Mount Sample Widget
10. verify remount succeeds
```
