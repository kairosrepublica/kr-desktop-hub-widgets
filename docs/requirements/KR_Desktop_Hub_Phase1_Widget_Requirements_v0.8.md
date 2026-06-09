# KR Desktop Hub Phase 1 Widget Requirements v0.8

## Supersedes

```text
KR_Desktop_Hub_Phase1_Widget_Requirements_v0.7.md
```

## Universal Widget-frame rule

Every production Widget uses the versioned shared `WidgetFrame` unless a reviewed exception is approved.

The frame must provide:

```text
collapse
expand
capability-scoped self-close request
adaptive full-frame height reporting
600-device-independent-pixel minimum width
responsive-width forwarding
fixed outer-popup boundary
```

A Widget may request only its own governed actions. The self-action sink is bound at mount time and exposes no arbitrary target Widget identifier. A Widget may request its own close action, but it may not close another Widget, close CoreHost, directly uninstall a package or resize the CoreHost outer popup.

## Shared framework restriction

`KRDesktopHub.WidgetFramework` may contain reusable UI and layout infrastructure only. It must not contain World Time-Space business logic, Trading Clock business logic or shared mutable Widget state.
