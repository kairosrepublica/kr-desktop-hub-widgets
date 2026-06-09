# KR Desktop Hub CoreHost Thin Integration Adapter — Deferred v1.0

## Decision

Widget-content framework development proceeds without a CoreHost upgrade.

Final production installation and runtime mounting still require a narrow CoreHost maintenance checkpoint.

## Deferred adapter scope

```text
read approved installed package entry assembly and entry type
load approved external Widget-content assembly
instantiate approved surface factory
register factory with existing CoreHost visual-surface registry
unregister safely on removal or disable when required by host policy
add Trading Clock approved tray-state keys
run real Windows installation, mount, collapse, expand and scrolling replay
```

## Scope exclusion

Do not redesign the CoreHost popup. Do not move Widget business UI into CoreHost. Do not allow Widgets to own the Windows tray icon.


## Pre-publication validation note

The external Widget repository must complete its isolated Windows build-first gate and PreviewShell smoke replay before this deferred CoreHost integration checkpoint begins.


## Public validation domain

Public validation is manifest-scoped. Validators must read `PUBLIC_PAYLOAD_MANIFEST.json` and scan only its explicit public whitelist plus the manifest itself. Local operator controls such as `.ai_co-coder_handoff`, `.bak`, build output and Python caches are outside the public validation domain and must never trigger privacy-scan failures or enter a public commit. Unexpected files outside declared local-control paths remain blockers.


## Publisher validation-domain note — v1.0.6

Repository publication validates explicit manifest files and tracked Git state only. Local handoff, backup and operator-note files are outside the public payload and must not be recursively scanned or staged.
