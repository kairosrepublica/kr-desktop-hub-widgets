# KR Desktop Hub Widgets Roadmap

## Shared Widget Framework

- [x] Establish independent Widgets repository candidate.
- [x] Add shared content-surface foundation.
- [x] Add reusable `WidgetFrame`.
- [x] Add collapse and expand behavior.
- [x] Add capability-scoped self-close request behavior.
- [x] Add adaptive full-frame height reporting.
- [x] Add PreviewShell interaction replay.
- [x] Add pure policy tests.
- [x] Add Windows continuous-integration workflow.
- [ ] Run Owner-machine Windows `.NET` build.
- [ ] Run Owner PreviewShell acceptance.
- [ ] Create or push the public Widgets repository checkpoint.
- [ ] Wait for remote continuous integration to pass.

## Widget 01 — KR World Time-Space

- [ ] Implement isolated production project on top of `WidgetFrame`.
- [ ] Implement 600-device-independent-pixel baseline.
- [ ] Implement reviewed wide responsive mode.
- [ ] Implement city-card grid and adaptive desired-height reporting.
- [ ] Implement local-city persistence.
- [ ] Implement Add city and Remove city commands through governed boundaries.
- [ ] Add Widget-specific tests.
- [ ] Build and install `.krwidget.zip` after CoreHost integration is available.

## Widget 02 — KR Trading Clock

- [ ] Implement isolated production project on top of `WidgetFrame`.
- [ ] Implement 600-device-independent-pixel baseline.
- [ ] Implement reviewed wide responsive mode.
- [ ] Implement market-session timeline and adaptive desired-height reporting.
- [ ] Implement constrained tray-state request logic.
- [ ] Add Widget-specific tests.
- [ ] Build and install `.krwidget.zip` after CoreHost integration is available.

## Deferred CoreHost integration checkpoint

- [ ] Add the narrow external Widget-content surface adapter.
- [ ] Wire host persistence to `IWidgetSelfActionSink`.
- [ ] Add approved Trading Clock tray-state keys.
- [ ] Run real Windows package-install and mount replay.

## Documentation checkpoint completed

- `KRDesktopHub_WidgetFrame_Widget_Developer_Handbook_v1.0.md` is the canonical single-file public onboarding entry point for future AI co-coders.
