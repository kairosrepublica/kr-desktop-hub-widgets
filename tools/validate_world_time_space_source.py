from __future__ import annotations

import json
import re
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

REQUIRED = [
    'src/KRDesktopHub.Widget.WorldTimeSpace/KRDesktopHub.Widget.WorldTimeSpace.csproj',
    'src/KRDesktopHub.Widget.WorldTimeSpace/manifest.json',
    'src/KRDesktopHub.Widget.WorldTimeSpace/Presentation/WorldTimeSpaceWidgetSurface.xaml',
    'src/KRDesktopHub.Widget.WorldTimeSpace/Presentation/WorldTimeSpaceWidgetSurface.xaml.cs',
    'src/KRDesktopHub.Widget.WorldTimeSpace/Presentation/WorldTimeSpaceWidgetSurfaceFactory.cs',
    'src/KRDesktopHub.Widget.WorldTimeSpace/Domain/WorldTimeSpaceModel.cs',
    'src/KRDesktopHub.Widget.WorldTimeSpace/Domain/WorldTimeSpaceLayoutPolicy.cs',
    'tests/KRDesktopHub.Widget.WorldTimeSpace.Tests/Program.cs',
    'tools/build_world_time_space_package.py',
    'tools/validate_world_time_space_package.py',
    'docs/widgets/KR_World_Time_Space_Widget_v0.1.0.md',
    'docs/widgets/KR_World_Time_Space_Install_Acceptance_Gate_v0.1.0.md',
    'docs/upstream/KR_Desktop_Hub_CoreHost_Widget_Capability_Errata_v2.0.0.md',
    'docs/framework/KRDesktopHub_WidgetFramework_AI_CoCoder_Handoff_v1.1.md',
]


def fail(message: str) -> None:
    raise SystemExit(f'FAIL: {message}')


def main() -> int:
    for rel in REQUIRED:
        if not (ROOT / rel).is_file():
            fail(f'missing World Time-Space file: {rel}')
    ET.parse(ROOT / 'src/KRDesktopHub.Widget.WorldTimeSpace/KRDesktopHub.Widget.WorldTimeSpace.csproj')
    ET.parse(ROOT / 'src/KRDesktopHub.Widget.WorldTimeSpace/Presentation/WorldTimeSpaceWidgetSurface.xaml')
    xaml = (ROOT / 'src/KRDesktopHub.Widget.WorldTimeSpace/Presentation/WorldTimeSpaceWidgetSurface.xaml').read_text(encoding='utf-8')
    code = (ROOT / 'src/KRDesktopHub.Widget.WorldTimeSpace/Presentation/WorldTimeSpaceWidgetSurface.xaml.cs').read_text(encoding='utf-8')
    model = (ROOT / 'src/KRDesktopHub.Widget.WorldTimeSpace/Domain/WorldTimeSpaceModel.cs').read_text(encoding='utf-8')
    manifest = json.loads((ROOT / 'src/KRDesktopHub.Widget.WorldTimeSpace/manifest.json').read_text(encoding='utf-8'))
    if not xaml.lstrip().startswith('<framework:WidgetContentSurfaceBase'):
        fail('World Time-Space XAML root must derive from WidgetContentSurfaceBase')
    for marker in [
        'TimeShiftSlider',
        'AddCityPopup',
        'ChooserSearchBox',
        'AvailableCitiesList',
    ]:
        if marker not in xaml:
            fail(f'missing World Time-Space XAML marker: {marker}')
    for marker in [
        'WorldTimeSpaceModel.MaximumVisibleCities',
        'RefreshDesiredHeight()',
        'RemoveCityForTesting("local")',
        'BuildSurfaceContextMenu()',
        'Height = MeasureExpandedDesiredHeightDip();',
    ]:
        if marker not in code and marker not in (ROOT / 'src/KRDesktopHub.WidgetFramework.PreviewShell/MainWindow.xaml.cs').read_text(encoding='utf-8'):
            fail(f'missing World Time-Space code marker: {marker}')
    if 'MaximumVisibleCities = 21' not in model:
        fail('World Time-Space maximum city rule missing')
    if 'LocalCityId' not in model:
        fail('World Time-Space local protection marker missing')
    if manifest.get('widget_id') != 'kr.world-time-space':
        fail('World Time-Space manifest id mismatch')
    if manifest.get('preferred_expanded_height_dip') != 220:
        fail('World Time-Space manifest default height mismatch')
    if manifest.get('entry_type') != 'KRDesktopHub.Widget.WorldTimeSpace.Presentation.WorldTimeSpaceWidgetSurfaceFactory':
        fail('World Time-Space manifest entry type mismatch')
    if re.search(r'\b_frame\.', (ROOT / 'src/KRDesktopHub.WidgetFramework.PreviewShell/MainWindow.xaml.cs').read_text(encoding='utf-8')):
        fail('PreviewShell direct nullable _frame dereference detected')
    solution = (ROOT / 'KRDesktopHub.Widgets.sln').read_text(encoding='utf-8')
    if solution.count('\nGlobal\n') != 1 or solution.count('\nEndGlobal\n') != 1:
        fail('solution Global block must appear exactly once')
    if solution.count('KRDesktopHub.Widget.WorldTimeSpace"') != 1:
        fail('World Time-Space solution project entry must appear exactly once')
    if solution.count('KRDesktopHub.Widget.WorldTimeSpace.Tests"') != 1:
        fail('World Time-Space tests solution project entry must appear exactly once')
    print('WORLD_TIME_SPACE_SOURCE_VALIDATION PASS')
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
