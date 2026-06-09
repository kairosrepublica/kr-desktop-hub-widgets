# KR Desktop Hub WidgetFramework AI Co-Coder Handoff v1.1

## Verified framework checkpoint

```text
Document role:
single-file public handoff for immediate AI co-coder onboarding

Published repository:
kairosrepublica/kr-desktop-hub-widgets

Verified public baseline commit:
2dcdee7c0702fa02b9eb37c5b46aa8544c392fc7

Owner-machine validation:
PASS — Windows .NET build with zero warnings and zero errors
PASS — 18 / 18 WidgetFrame policy tests
PASS — PreviewShell unattended smoke replay
PASS — origin/main remote verification

Pinned CoreHost release:
v2.0.0

Pinned Widget-level framework:
KRDesktopHub.WidgetFramework Interactive WidgetFrame v0.2.1
```

## Non-negotiable publisher rule

```text
PUBLIC_CANDIDATE artifact:
strict explicit-manifest closure scan

Owner-local repository workspace:
tracked Git files only
never recursively enumerate or scan unrelated untracked local files

publication staging:
git add -- <explicit whitelist>
```

## Capability-key authority

For package manifests, use the pinned CoreHost source-level `WidgetCapabilityIds` constants. The valid keys required by the first Widget are:

```text
ui.surface
height.report
state.persist
context-menu.register
dialog.request
```

Do not substitute simplified prose aliases such as `ui.context-menu` or `ui.dialog`.

## Immediate-use prompt

```text
Activate KREC Execution Mode.

Use KRDesktopHub_WidgetFramework_AI_CoCoder_Handoff_v1.1.md as the single-file Widget development authority.

Freeze exactly one Widget scope. Do not reopen the architecture debate. Implement the Widget inside kairosrepublica/kr-desktop-hub-widgets on top of KRDesktopHub.WidgetFramework Interactive WidgetFrame v0.2.1.

Do not mutate CoreHost unless a verified platform-level blocker is isolated and escalated.

Run risk-matched build, tests and PreviewShell smoke before asking the Owner to execute any publisher.
```

---

## Integrated developer handbook

# KR Desktop Hub WidgetFrame Widget Developer Handbook v1.0

## Status and intended use

```text
Document role:
single-file public onboarding and execution handbook for future AI co-coders

Pinned CoreHost release:
v2.0.0

Pinned CoreHost delivered commit:
0f880565dd96a59a443beb450f16a680015605f8

Pinned Widget-level framework:
KRDesktopHub.WidgetFramework Interactive WidgetFrame v0.2.1

Primary repository for production Widgets:
kairosrepublica/kr-desktop-hub-widgets

CoreHost repository:
kairosrepublica/kr-desktop-hub-corehost
```

This handbook is deliberately self-contained. A future AI co-coder should be able to begin a new production Widget from this file without reopening the architecture debate.

This handbook is not permission to invent missing runtime seams. Source code, the pinned package schema and validated runtime evidence remain authoritative when a contradiction appears.

---

## 1. Start here: the development decision tree

### 1.1 New production Widget

Use this path when building a new Widget such as `kr.world-time-space` or `kr.trading-clock`:

```text
1. Create one isolated Widget project.
2. Depend only on the released CoreHost Contracts, released Widget SDK when useful,
   and versioned KRDesktopHub.WidgetFramework.
3. Create one Widget-specific lifecycle class.
4. Create one Widget-specific visual surface factory.
5. Create one Widget-specific content surface derived from WidgetContentSurfaceBase.
6. Mount the content surface through WidgetFrame.
7. Declare the narrowest possible capability set.
8. Validate at 600 DIP, 720–899 DIP and 900 DIP or above.
9. Build one independent .krwidget.zip package.
10. Install through CoreHost Widget Management.
11. Run Owner-machine acceptance.
12. Commit, push and release inside the Widgets repository only.
```

### 1.2 CoreHost bug or missing platform seam

Stop Widget implementation and escalate only when the problem belongs to the host platform:

```text
package installer failure
catalog discovery failure
CoreHost visual-surface registration failure
host-level scrolling failure
Widget Management failure
tray-icon broker limitation
floating-dialog broker limitation
non-activating popup interaction limitation
```

Do not patch CoreHost from inside a production Widget project.

### 1.3 Widget-specific bug

Keep the fix in the Widget project when it concerns:

```text
business logic
Widget-local state
Widget-local settings
Widget content layout
Widget-specific responsive behavior
Widget-specific data model
Widget-specific tests
```

---

## 2. Repository boundary

### 2.1 CoreHost owns the platform

The CoreHost repository owns:

```text
application lifecycle
outer tray popup
Windows tray icon
Widget package installer
Widget Manager
installed-catalog discovery
generic host-level scrolling
capability authorization
governed brokers
CoreHost diagnostics
CoreHost regression fixtures
```

### 2.2 Widgets repository owns production Widgets

The Widgets repository owns:

```text
KRDesktopHub.WidgetFramework
production Widget source
production Widget requirements
production Widget prototypes
Widget-specific tests
Widget-specific manifests
Widget-specific state schemas
Widget-specific settings schemas
Widget-specific package scripts
Widget-specific changelogs
Widget release artifacts
```

### 2.3 Dependency direction

Allowed:

```text
production Widget
  depends on
released KRDesktopHub.Contracts
  and optionally
released KRDesktopHub.WidgetSdk
  and
versioned KRDesktopHub.WidgetFramework
```

Forbidden:

```text
CoreHost imports production Widget code
Widget imports CoreHost implementation assemblies
Widget imports another Widget runtime
Widget reads or mutates another Widget's state
Widget shares mutable runtime state with another Widget
Widget owns the Windows tray icon
Widget resizes the CoreHost outer popup
Widget triggers installed-catalog discovery
Widget directly writes into CoreHost configuration files
```

---

## 3. Three UI layers: do not mix them

### 3.1 CoreHost outer popup

CoreHost owns the Windows tray popup. The popup is an Owner-controlled viewport:

```text
default width:
600 DIP

minimum width:
600 DIP

outer popup width and height:
never resized by a Widget

overflow:
handled through CoreHost host-level vertical scrolling
```

`DIP` means device-independent pixel, the Windows logical-pixel unit that remains stable across display scaling.

### 3.2 CoreHost host card

CoreHost `v2.0.0` already contains a host-level `WidgetHostCard`. It binds installed-catalog state, title metadata, collapse state and the content presenter. This remains CoreHost infrastructure.

### 3.3 Widget-level `WidgetFrame`

`KRDesktopHub.WidgetFramework` provides a Widget-level content frame for production Widget projects.

It standardizes:

```text
Widget title region
Widget subtitle region
collapse and expand request
self-close request
content-surface mounting
adaptive full-frame height reporting
responsive-width forwarding
```

It is not the outer popup and must never close CoreHost.

### 3.4 Transitional integration note

CoreHost `v2.0.0` exposes a Windows visual-surface registry with:

```text
Register(widgetId, factory)
Unregister(widgetId)
TryCreate(widgetId)
```

The final production integration checkpoint still needs a thin host adapter that loads an installed external Widget package, instantiates its approved surface factory and registers that factory into the existing CoreHost registry.

This deferred adapter is narrow. It does not move business UI into CoreHost.

---

## 4. CoreHost lifecycle contracts

A lifecycle Widget implements:

```csharp
public interface IKrWidget
{
    WidgetDescriptor Descriptor { get; }

    Task InitializeAsync(
        IWidgetContext context,
        CancellationToken cancellationToken);

    Task StartAsync(CancellationToken cancellationToken);

    Task PauseAsync(CancellationToken cancellationToken);

    Task ResumeAsync(CancellationToken cancellationToken);

    Task StopAsync(CancellationToken cancellationToken);
}
```

Use lifecycle methods for runtime behavior. Do not hide permanent loops in constructors or visual controls.

### 4.1 Host-provided context

CoreHost supplies controlled services through:

```csharp
public interface IWidgetContext
{
    IWidgetLogger Logger { get; }
    IWidgetScheduler Scheduler { get; }
    IWidgetStateStore StateStore { get; }
    IWidgetSettingsStore SettingsStore { get; }
    IEventBus EventBus { get; }
    ICommandRegistry Commands { get; }
    IClock Clock { get; }
    ILocalizationService Localization { get; }
    IWidgetNotificationClient Notifications { get; }
}
```

### 4.2 CoreHost SDK helper

When useful, derive the lifecycle class from:

```csharp
KrWidgetBase
```

Override only the hooks needed by the Widget:

```text
OnInitializeAsync
OnStartAsync
OnPauseAsync
OnResumeAsync
OnStopAsync
```

The SDK also provides helper methods for Widget-specific settings and state:

```text
GetSettingAsync
ReadStateAsync
WriteStateAsync
```

### 4.3 Activation modes

Choose the narrowest appropriate runtime mode:

```text
AlwaysOn
OnDemand
ScheduledWindow
PeriodicRun
EventTriggered
ManualOnly
```

---

## 5. WidgetFrame contracts

### 5.1 Content-surface factory

Every production visual Widget creates a factory:

```csharp
public interface IWidgetContentSurfaceFactory
{
    string WidgetId { get; }

    FrameworkElement Create(WidgetSurfaceMountContext context);
}
```

The factory identity must match the mounted Widget identity.

### 5.2 Mount context

The framework mounts each visual surface with:

```csharp
public sealed record WidgetSurfaceMountContext(
    string WidgetId,
    double InitialHostWidthDip,
    bool InitiallyCollapsed,
    IWidgetDesiredHeightSink DesiredHeightSink,
    IWidgetSelfActionSink SelfActionSink);
```

The context rejects:

```text
blank Widget identity
missing height sink
missing self-action sink
width below 600 DIP
NaN width
infinite width
```

### 5.3 Self-action sink

The action sink is deliberately bound to the currently mounted Widget:

```csharp
public interface IWidgetSelfActionSink
{
    void RequestCollapsedState(bool collapsed);

    void RequestCloseSelf();
}
```

This interface intentionally exposes no arbitrary target Widget identifier.

Binding rule:

```text
A Widget may request only:
close itself
collapse itself
expand itself

A Widget may not:
close another Widget
close CoreHost
uninstall its own package directly
uninstall another Widget
mutate another Widget's state
```

### 5.4 Desired-height sink

The Widget reports its own desired content height:

```csharp
public interface IWidgetDesiredHeightSink
{
    void ReportDesiredHeight(
        string widgetId,
        double desiredHeightDip);
}
```

The framework relays the final full-frame height to the host boundary.

### 5.5 Content surface base class

A production content control should derive from:

```csharp
WidgetContentSurfaceBase
```

The derived surface must:

```text
initialize its visual tree
construct a WidgetHeightBudget
override MeasureExpandedDesiredHeightDip()
call InitializeSurface() once after visual-tree initialization
call RefreshDesiredHeight() when dynamic content changes
optionally react to responsive-mode changes
optionally react to collapsed-state changes
```

### 5.6 WidgetFrame behavior

Expanded full-frame height:

```text
header height + current adaptive content height
```

Collapsed full-frame height:

```text
header height only
```

Collapsed content uses `Visibility.Collapsed`, so content leaves the Windows Presentation Foundation layout pass.

Dynamic content may make the frame taller or shorter. The outer CoreHost popup remains unchanged.

---

## 6. Responsive-width and compact-height rules

### 6.1 Mandatory width modes

The current shared policy defines:

```text
Baseline:
600–719 DIP

Wide:
720–899 DIP

ExtraWide:
900 DIP and above
```

The Widget must fully function at 600 DIP.

### 6.2 Width growth must improve density

Above 600 DIP, use additional width to:

```text
reduce unnecessary wrapping
increase useful horizontal columns
place related controls on one row
lengthen timelines or charts
reduce total vertical rows
preserve or reduce Widget height
```

Do not use extra width to:

```text
inflate padding
inflate blank margins
inflate fonts without a readability need
increase height merely because width increased
```

### 6.3 Height budget

Each Widget content surface declares:

```csharp
new WidgetHeightBudget(
    PreferredExpandedHeightDipAt600: ...,
    MinimumCollapsedHeightDip: 44,
    MaximumRecommendedExpandedHeightDipAt600: ...,
    WideLayoutHeightBehavior: WidgetWideHeightBehavior.PreserveOrReduce,
    OverflowStrategy: "CoreHost host-level scrolling",
    CompactnessRationale: "...");
```

Allowed wide-layout behaviors:

```text
Preserve
Reduce
PreserveOrReduce
```

Wider layouts must not inflate height for equivalent content.

### 6.4 Outer-popup invariant

The following actions must not resize the CoreHost popup:

```text
Widget expand
Widget collapse
Widget refresh
Widget content growth
Widget content shrinkage
```

If stacked content exceeds the viewport, CoreHost activates host-level scrolling.

---

## 7. CoreHost capability governance

Capabilities are deny-by-default. Declaring a string in `manifest.json` is not enough.

Access requires:

```text
known capability identifier
brokered capability enabled by the CoreHost release
manifest declaration
explicit approval for the Widget
governed broker interface
```

### 7.1 Capability catalog from CoreHost v2.0.0

| Capability | Current role |
|---|---|
| `clock.read` | Brokered |
| `notification.send` | Brokered |
| `network.http` | Reserved; unavailable |
| `calendar.read` | Reserved; unavailable |
| `file.read.scoped` | Reserved; unavailable |
| `file.write.scoped` | Reserved; unavailable |
| `shell.execute` | Prohibited |
| `script.execute` | Prohibited |
| `ui.surface` | Declared visual-surface capability |
| `height.report` | Declared governed height-report capability |
| `settings.persist` | Declared governed settings capability |
| `state.persist` | Declared governed state capability |
| `context-menu.register` | Declared governed context-menu capability |
| `dialog.request` | Declared governed dialog capability |
| `tray-icon.request` | Declared governed tray-icon capability |
| `diagnostics.write` | Declared governed diagnostic capability |

Do not assume reserved capabilities are usable merely because their contracts exist.

### 7.2 Authorization result codes

CoreHost distinguishes:

```text
Allowed
UnknownCapability
ProhibitedCapability
ReservedCapabilityUnavailable
NotDeclared
NotApproved
```

---

## 8. CoreHost broker contracts

### 8.1 Clock broker

```csharp
public interface IWidgetClockBroker
{
    Task<WidgetLocalClockSnapshot> ReadLocalClockAsync(
        string widgetId,
        IReadOnlySet<string> declaredCapabilities,
        CancellationToken cancellationToken);
}
```

Requires:

```text
clock.read
```

### 8.2 Notification broker

```csharp
public interface IWidgetNotificationBroker
{
    Task SendAsync(
        string widgetId,
        IReadOnlySet<string> declaredCapabilities,
        WidgetNotificationBrokerRequest request,
        CancellationToken cancellationToken);
}
```

Requires:

```text
notification.send
```

### 8.3 HTTP and scoped-file brokers

Contracts exist for forward-compatible design:

```text
IWidgetHttpBroker
IWidgetScopedFileBroker
```

But the corresponding capabilities remain reserved and unavailable in CoreHost `v2.0.0`.

### 8.4 Host integration context

Where host integration is available, CoreHost exposes:

```csharp
public interface IWidgetHostIntegrationContext : IWidgetContext
{
    IWidgetHostLayoutClient HostLayout { get; }
    IWidgetDialogBroker Dialogs { get; }
    IWidgetTrayIconBroker TrayIcons { get; }
}
```

### 8.5 Layout client

```csharp
public interface IWidgetHostLayoutClient
{
    Task ReportDesiredHeightAsync(
        string widgetId,
        IReadOnlySet<string> declaredCapabilities,
        double desiredHeightDip,
        double maximumViewportHeightDip,
        CancellationToken cancellationToken);
}
```

A Widget reports internal desired height. It does not resize the outer popup.

### 8.6 Floating-dialog broker

```csharp
public interface IWidgetDialogBroker
{
    Task<WidgetDialogResult> RequestAsync(
        string widgetId,
        IReadOnlySet<string> declaredCapabilities,
        WidgetDialogRequest request,
        CancellationToken cancellationToken);
}
```

Use the dialog broker for temporary workflows that require text entry, keyboard-intensive editing, input-method-editor composition or accessibility focus management.

### 8.7 Tray-icon broker

```csharp
public interface IWidgetTrayIconBroker
{
    Task SubmitAsync(
        string widgetId,
        IReadOnlySet<string> declaredCapabilities,
        WidgetTrayIconRequest request,
        CancellationToken cancellationToken);

    Task WithdrawAsync(
        string widgetId,
        IReadOnlySet<string> declaredCapabilities,
        string requestId,
        CancellationToken cancellationToken);

    WidgetTrayIconSelection GetCurrent();
}
```

Widgets never own the Windows tray icon and never submit arbitrary icon-file paths.

CoreHost `v2.0.0` currently maps built-in tray visual-state keys only:

```text
corehost.default
corehost.information
corehost.warning
corehost.error
corehost.shield
```

Future Widget-specific states require explicit CoreHost-owned registry additions with approved built-in assets.

---

## 9. Non-activating tray-popup interaction rule

The CoreHost main popup is a non-activating tray surface:

```text
ShowActivated = false
ShowInTaskbar = false
WS_EX_NOACTIVATE = enabled on MainWindow only
```

Mouse interaction inside the popup is allowed.

A production Widget that requires:

```text
text entry
keyboard-intensive editing
input-method-editor composition
accessibility focus workflow
```

must request a governed host-owned dialog instead of embedding the editable workflow directly in the non-activating tray popup.

This matters for workflows such as:

```text
Add city...
search location
edit complex settings
select data source
```

---

## 10. Production package contract

### 10.1 Distribution format

Production package extension:

```text
.krwidget.zip
```

The ZIP must contain a root-level:

```text
manifest.json
```

### 10.2 Canonical manifest format

Use the canonical snake_case package schema:

```json
{
  "manifest_schema_version": 1,
  "widget_id": "kr.example-widget",
  "display_name": "KR Example Widget",
  "package_version": "0.1.0",
  "required_contracts_version": "1.0.0",
  "minimum_host_version": "2.0.0",
  "entry_assembly": "KRDesktopHub.Widget.Example.dll",
  "entry_type": "KRDesktopHub.Widget.Example.ExampleWidget",
  "activation_mode": "OnDemand",
  "capabilities": [
    "ui.surface",
    "height.report",
    "state.persist",
    "settings.persist"
  ],
  "default_enabled": true,
  "default_collapsed": false,
  "preferred_expanded_height_dip": 220,
  "minimum_collapsed_height_dip": 44,
  "settings_schema_version": 1,
  "state_schema_version": 1
}
```

### 10.3 Manifest helper caveat

CoreHost `v2.0.0` also contains an older SDK helper named:

```text
WidgetManifestFile
```

That helper emits a camelCase runtime manifest shape. Do not use that helper as the source of a new production `.krwidget.zip` manifest until the SDK and canonical package schema are harmonized.

For new production packages:

```text
canonical package manifest:
snake_case schema v1.2

legacy SDK helper:
compatibility reference only
```

### 10.4 Installer security rules

The CoreHost validated installer:

```text
discovers only .krwidget.zip files from the governed inbox
never auto-installs or auto-runs dropped files
stages before installation
rejects path traversal
rejects absolute archive paths
rejects duplicate archive paths
enforces archive limits
validates the root manifest
checks CoreHost compatibility
checks requested capabilities
verifies the declared DLL
backs up replacement installations
rolls back failed replacement installations
quarantines rejected packages with a reason file
```

Use Widget Management to install packages. Do not manually copy files into guessed installed-package folders.

---

## 11. Minimal isolated Widget project template

Recommended structure:

```text
src/
  KRDesktopHub.Widget.Example/
    KRDesktopHub.Widget.Example.csproj
    ExampleWidget.cs
    ExampleWidgetSurfaceFactory.cs
    ExampleWidgetSurface.xaml
    ExampleWidgetSurface.xaml.cs
    manifest.json

tests/
  KRDesktopHub.Widget.Example.Tests/

packages/
  kr.example-widget/
```

### 11.1 Visual surface factory

```csharp
using System.Windows;
using KRDesktopHub.WidgetFramework.Contracts;

namespace KRDesktopHub.Widget.Example;

public sealed class ExampleWidgetSurfaceFactory : IWidgetContentSurfaceFactory
{
    public string WidgetId => "kr.example-widget";

    public FrameworkElement Create(WidgetSurfaceMountContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!string.Equals(
            context.WidgetId,
            WidgetId,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Factory {WidgetId} cannot mount Widget {context.WidgetId}.");
        }

        return new ExampleWidgetSurface(context);
    }
}
```

### 11.2 Content surface

```csharp
using KRDesktopHub.WidgetFramework.Contracts;
using KRDesktopHub.WidgetFramework.Layout;
using KRDesktopHub.WidgetFramework.Presentation;

namespace KRDesktopHub.Widget.Example;

public partial class ExampleWidgetSurface : WidgetContentSurfaceBase
{
    public ExampleWidgetSurface(WidgetSurfaceMountContext mountContext)
        : base(
            mountContext,
            new WidgetHeightBudget(
                PreferredExpandedHeightDipAt600: 220,
                MinimumCollapsedHeightDip: 44,
                MaximumRecommendedExpandedHeightDipAt600: 220,
                WideLayoutHeightBehavior:
                    WidgetWideHeightBehavior.PreserveOrReduce,
                OverflowStrategy: "CoreHost host-level scrolling",
                CompactnessRationale:
                    "Example surface keeps required information dense."))
    {
        InitializeComponent();
        InitializeSurface();
    }

    protected override double MeasureExpandedDesiredHeightDip()
    {
        return ResponsiveMode switch
        {
            WidgetResponsiveMode.Baseline => 220,
            WidgetResponsiveMode.Wide => 210,
            WidgetResponsiveMode.ExtraWide => 196,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    protected override void OnResponsiveModeChanged(
        WidgetResponsiveMode previousMode,
        WidgetResponsiveMode nextMode)
    {
        // Reflow content here, then call RefreshDesiredHeight()
        // when dynamic content has changed.
    }
}
```

### 11.3 Frame mounting

```csharp
var frame = new WidgetFrame(
    new ExampleWidgetSurfaceFactory(),
    mountContext,
    new WidgetFrameOptions(
        Title: "KR Example Widget",
        Subtitle: "Compact production surface"));
```

---

## 12. Context menu and temporary workflow rule

Use permanent UI rows only for frequently used actions.

Move secondary actions into context menus:

```text
Add city...
Remove city
Open settings...
Refresh data
```

Move temporary complex workflows into CoreHost-owned dialogs:

```text
city chooser
search box
calendar picker
advanced configuration
```

The floating dialog must not be clipped by Widget bounds.

---

## 13. State, settings and diagnostics

### 13.1 State

Use Widget-specific state storage only:

```text
IWidgetStateStore
```

Examples:

```text
selected cities
collapsed market rows
last accepted data snapshot
last successful refresh timestamp
```

### 13.2 Settings

Use Widget-specific settings storage only:

```text
IWidgetSettingsStore
```

Examples:

```text
time display format
market visibility
time-zone override
notification opt-in
```

### 13.3 Diagnostics

Log sanitized operational evidence only.

Never log:

```text
passwords
tokens
API keys
credentials
private certificates
raw secrets
private Owner instructions
```

---

## 14. PreviewShell workflow

Use:

```text
KRDesktopHub.WidgetFramework.PreviewShell
```

PreviewShell is a development fixture, not a replacement CoreHost.

Mandatory replay:

```text
1. Mount the Widget.
2. Review at 600 DIP.
3. Review at 760 DIP.
4. Review at 960 DIP.
5. Collapse the Widget.
6. Confirm body content leaves the layout pass.
7. Confirm reported height becomes header-only.
8. Expand the Widget.
9. Confirm content returns.
10. Trigger content growth.
11. Confirm frame height increases.
12. Trigger content shrinkage.
13. Confirm frame height decreases.
14. Trigger RequestCloseSelf().
15. Confirm only the mounted Widget unmounts.
16. Confirm CoreHost or PreviewShell remains running.
17. Remount the Widget.
```

---

## 15. Required automated tests

Every production Widget must include tests for:

```text
stable Widget identity
manifest parse
minimum capability declaration
600-DIP baseline layout
719-DIP baseline edge
720-DIP wide edge
899-DIP wide edge
900-DIP extra-wide edge
below-600 rejection
NaN-width rejection
infinite-width rejection
collapse header-only height
expand full-frame height
content-height growth
content-height shrinkage
wide-layout no-height-inflation
self-close only
no arbitrary-target close interface
no outer-popup resize request
state persistence
settings persistence
sanitized diagnostics
package root manifest
entry DLL presence
```

Widget-specific tests must also cover business logic.

---

## 16. Package validation and installation replay

Use this release sequence:

```text
1. Run static validation.
2. Run Widget-specific unit tests.
3. Build the Widget project on Windows.
4. Build the .krwidget.zip package.
5. Verify SHA-256.
6. Install through CoreHost Widget Management.
7. Confirm staged validation PASS.
8. Confirm package activation PASS.
9. Confirm visual-surface registration PASS after the thin adapter exists.
10. Confirm collapse and expand remain discovery-free.
11. Confirm self-close hides only the current Widget.
12. Confirm CoreHost remains running.
13. Confirm host-level overflow scrolling.
14. Confirm restart persistence.
15. Commit and push one honest scoped checkpoint.
16. Publish a Widget Release when externally meaningful.
```

---

## 17. CoreHost discovery boundary

Widgets must not trigger installed-catalog discovery.

Filesystem discovery is reserved for:

```text
startup
manual Refresh
successful package install
successful package uninstall
explicit recovery
```

Ordinary state-only operations remain discovery-free:

```text
collapse
expand
enable
disable
move up
move down
desired-height report
visual rerender
```

---

## 18. Product separation rule

`KR World Time-Space` and `KR Trading Clock` remain independent production Widgets.

They may both depend on:

```text
released CoreHost Contracts
released CoreHost Widget SDK when useful
versioned KRDesktopHub.WidgetFramework
```

They must not share:

```text
business runtime
mutable state
settings store
data model
holiday pack
market-calendar pack
tests
manifest
package
release
```

Shared UI primitives belong only in the versioned Framework package.

---

## 19. Known deferred integration work

Do not falsely report the following as complete:

```text
external package assembly loading into CoreHost
surface-factory registration from installed package metadata
surface-factory unregistration after removal or disable
final Windows package-install interaction fixture
Trading Clock-specific approved tray visual-state keys
Owner-machine acceptance
```

These belong to a later thin CoreHost integration checkpoint.

---

## 20. AI co-coder immediate-start prompt

Use this exact prompt with this handbook:

```text
Activate KREC Execution Mode.

Use KRDesktopHub_WidgetFrame_Widget_Developer_Handbook_v1.0.md as the single-file public Widget development entry point.

Do not restart the architecture debate.

Freeze exactly one production Widget scope.

Use the released CoreHost v2.0.0 boundary and KRDesktopHub.WidgetFramework Interactive WidgetFrame v0.2.1.

Keep production Widget source inside kairosrepublica/kr-desktop-hub-widgets.

Do not mutate CoreHost unless a verified platform-level blocker is isolated and escalated.

Return KREC_BOOT_AUDIT before implementation.
```

---

## 21. Pinned upstream reference map

The handbook integrates the following pinned CoreHost `v2.0.0` public sources:

```text
README.md

docs/api/
  KR_Desktop_Hub_CoreHost_Widget_Developer_API_v2.0.0.md
  KR_Desktop_Hub_CoreHost_API_Surface_Map_v2.0.0.md
  KR_Desktop_Hub_Widget_API_Batch1.md
  KR_Desktop_Hub_Widget_SDK_API_Batch6.md
  KR_Desktop_Hub_Universal_Widget_Framework_API_v1.0.md
  KR_Desktop_Hub_Widget_Broker_Contracts_API_Batch8D1.md
  KR_Desktop_Hub_Widget_Capability_Governance_API_Batch8D1.md
  KR_Desktop_Hub_Widget_Package_Installer_API_Batch8C1.md
  KR_Desktop_Hub_Widget_Package_Manifest_Schema_v1.2.json

src/KRDesktopHub.Contracts/
  WidgetContracts.cs
  WidgetCapabilityContracts.cs
  WidgetHostFrameworkContracts.cs

src/KRDesktopHub.WidgetSdk/
  WidgetSdk.cs

src/KRDesktopHub.App.Windows/
  MainWindow.xaml.cs
  App.xaml.cs
  WidgetHostCard.xaml.cs
  CoreHostPanelShellPolicy.cs
  WindowsInstalledWidgetVisualSurfaceRegistry.cs
  WindowsWidgetFrameworkServices.cs
```

The handbook also integrates the versioned Widgets-repository sources:

```text
src/KRDesktopHub.WidgetFramework/
  Contracts/
  Layout/
  Presentation/

samples/KRDesktopHub.WidgetFramework.SampleWidget/

src/KRDesktopHub.WidgetFramework.PreviewShell/

tests/KRDesktopHub.WidgetFramework.PolicyTests/
```

---

## 22. Final boundary statement

The operating model is simple:

```text
CoreHost owns the governed desktop platform.
WidgetFrame owns reusable Widget-level UI mechanics.
Each production Widget owns its own business behavior.
No Widget closes CoreHost.
No Widget closes another Widget.
No Widget silently reaches across repository boundaries.
```


## Appendix D — Mandatory build-first publication gate

Before any publisher mutates the formal Widgets workspace, it must copy the exact public candidate into an isolated temporary Windows staging directory and run:

```text
python tools/validate_framework.py
dotnet build KRDesktopHub.Widgets.sln -c Release
dotnet run --project tests/KRDesktopHub.WidgetFramework.PolicyTests/KRDesktopHub.WidgetFramework.PolicyTests.csproj -c Release --no-build
dotnet run --project src/KRDesktopHub.WidgetFramework.PreviewShell/KRDesktopHub.WidgetFramework.PreviewShell.csproj -c Release --no-build -- --smoke-test --smoke-result <temporary-result-path>
```

Only after all four gates pass may the publisher archive the formal workspace, amend an unpushed local root commit, create the GitHub repository or push.

A parsed XAML file is not proof that WPF partial classes share the same base type. The static validator must also verify the XAML root and code-behind base-class contract for every custom-root content surface.


## Public validation domain

Public validation is manifest-scoped. Validators must read `PUBLIC_PAYLOAD_MANIFEST.json` and scan only its explicit public whitelist plus the manifest itself. Local operator controls such as `.ai_co-coder_handoff`, `.bak`, build output and Python caches are outside the public validation domain and must never trigger privacy-scan failures or enter a public commit. Unexpected files outside declared local-control paths remain blockers.


## Public validation boundary — v1.0.6

The publisher must not recursively scan the Owner's mixed local workspace. Public validation consumes only `PUBLIC_PAYLOAD_MANIFEST.json` and its declared files. Git publication stages only the explicit whitelist. Unrelated local untracked files remain untouched and are never uploaded. Strict tree-closure scans are permitted only against an extracted public-candidate artifact, never against the Owner's mixed workspace.
