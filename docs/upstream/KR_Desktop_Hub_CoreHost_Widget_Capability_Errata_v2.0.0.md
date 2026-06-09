# KR Desktop Hub CoreHost Widget Capability Errata v2.0.0

For package manifests, the pinned CoreHost source-level `WidgetCapabilityIds` constants are authoritative.

Use:

```text
ui.surface
height.report
state.persist
context-menu.register
dialog.request
```

Do not substitute the simplified prose aliases `ui.context-menu` or `ui.dialog` in a production package manifest.
