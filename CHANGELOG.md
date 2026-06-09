# Changelog

## v1.0.6 — no-local-scan publisher correction

- Validator scans only explicit public-manifest files in mixed workspaces.
- Strict candidate-artifact closure is available only for extracted public-candidate validation.
- Publisher ignores unrelated untracked local files and stages only the explicit public whitelist.
- Existing repository backups preserve tracked state only; unrelated local files remain untouched.


## Unreleased — manifest-scoped validator hardening

- Scope every public validator pass to `PUBLIC_PAYLOAD_MANIFEST.json`.
- Exclude `.ai_co-coder_handoff`, `.bak`, `bin`, `obj` and Python cache directories from the public validation domain.
- Add manifest hash verification and reject unmanifested public-domain files.
- Preserve exact Git positive and deliberate trailing-whitespace negative fixtures against the manifest-scoped payload.

## Pre-publication correction — nullable-flow and PreviewShell initialization hardening

- Replaced custom-assertion nullable narrowing with a `?? throw` non-null local in the automated PreviewShell replay.
- Removed XAML-time `IsSelected="True"` from the width selector and moved baseline selection until after `InitializeComponent()`.
- Added public validator gates that reject direct nullable `_frame` and `_selfActionSink` dereferences.
- Preserved the build-first publisher rule: isolated Windows build, policy tests and unattended PreviewShell smoke replay must pass before formal workspace mutation.

## Pre-publication correction — build-first target-runtime gate

- Corrected `SampleWidgetSurface` XAML root to inherit `WidgetContentSurfaceBase`, matching its code-behind partial class.
- Added a static WPF partial-root validation gate.
- Added a real Windows PreviewShell `--smoke-test` replay for mount, responsive width, collapse, expand, self-close and remount.
- Made the automated smoke replay non-blocking: it writes a private result marker and exits without modal dialogs.
- Moved exact-candidate Windows `.NET` build and smoke gates into an isolated temporary staging directory before any formal workspace mutation.
- Preserved the unpushed local failed root commit as private evidence; the corrected publisher safely amends the unpushed root only after the isolated build passes.


## Documentation checkpoint — WidgetFrame Developer Handbook v1.0

- Added one self-contained Widget developer handbook for future AI co-coders.
- Integrated the pinned CoreHost `v2.0.0` Widget lifecycle, context, capability, broker, package, non-activating popup and discovery boundaries.
- Integrated the versioned `WidgetFrame v0.2.1` surface, self-action, adaptive-height and responsive-width contracts.
- Added starter templates, validation gates, package replay and immediate-start prompt.
- Preserved the deferred CoreHost thin integration adapter as an explicit later checkpoint.

## Unreleased

### Added

- `KRDesktopHub.WidgetFramework` interactive Widget-frame checkpoint `v0.2.1`.
- Reusable `WidgetFrame` Windows Presentation Foundation control.
- Widget-level collapse and expand behavior.
- Capability-scoped self-close behavior that preserves CoreHost authority.
- Full-frame adaptive-height policy: collapsed frame reports header height; expanded frame reports header plus content height.
- Runtime content-size observation through the frame content presenter.
- PreviewShell replay for collapse, expand, self-close request and remount.
- Windows GitHub Actions build-and-policy-test workflow.
- Static architecture markers and exact Git positive and negative fixtures.

### Preserved

- CoreHost remains owner of the outer popup, host-level scrolling, package inventory and tray-icon arbitration.
- Production Widgets remain isolated from one another.
- The later CoreHost thin integration adapter remains deferred.

### Pending target-runtime evidence

- Owner-machine Windows `.NET` build.
- PreviewShell manual interaction acceptance.
- GitHub repository creation or push.
- Remote continuous-integration result.

Generated candidate: 2026-06-09T16:42:11+03:00
## Unreleased — KR World Time-Space v0.1.0 candidate

- Added the first isolated production Widget project: `kr.world-time-space`.
- Added four-column 600-DIP city grid, responsive five- and six-column modes, Local protection, context-menu city management, time-space slider and adaptive height.
- Added Widget-local state abstraction and PreviewShell remount-persistence fixture.
- Added embedded offline fixed-date holiday baseline pack with explicit provenance limitation.
- Added canonical `.krwidget.zip` build and validation tools.
- Added Widget-specific domain tests and PreviewShell automated growth, shrinkage, collapse, expand and self-close replay.
- Added the standalone `KRDesktopHub_WidgetFramework_AI_CoCoder_Handoff_v1.1.md` onboarding handoff.
