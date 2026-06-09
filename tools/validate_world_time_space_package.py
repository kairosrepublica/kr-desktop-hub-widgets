from __future__ import annotations

import argparse
import json
import zipfile
from pathlib import Path, PurePosixPath

REQUIRED = {
    'manifest.json',
    'KRDesktopHub.Widget.WorldTimeSpace.dll',
    'KRDesktopHub.WidgetFramework.dll',
}


def fail(message: str) -> None:
    raise SystemExit(f'FAIL: {message}')


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument('package')
    args = parser.parse_args()
    package = Path(args.package).resolve()
    if not package.is_file():
        fail(f'package missing: {package}')
    if not package.name.endswith('.krwidget.zip'):
        fail('package must end with .krwidget.zip')
    with zipfile.ZipFile(package) as archive:
        names = archive.namelist()
        if len(names) != len(set(names)):
            fail('duplicate archive path')
        for name in names:
            pure = PurePosixPath(name)
            if pure.is_absolute() or '..' in pure.parts:
                fail(f'unsafe archive path: {name}')
        missing = REQUIRED - set(names)
        if missing:
            fail(f'missing package files: {sorted(missing)}')
        extras = set(names) - REQUIRED
        if extras:
            fail(f'unexpected package files: {sorted(extras)}')
        manifest = json.loads(archive.read('manifest.json').decode('utf-8'))
    expected = {
        'manifest_schema_version': 1,
        'widget_id': 'kr.world-time-space',
        'package_version': '0.1.0',
        'minimum_host_version': '2.0.0',
        'entry_assembly': 'KRDesktopHub.Widget.WorldTimeSpace.dll',
        'entry_type': 'KRDesktopHub.Widget.WorldTimeSpace.Presentation.WorldTimeSpaceWidgetSurfaceFactory',
    }
    for key, value in expected.items():
        if manifest.get(key) != value:
            fail(f'manifest mismatch: {key}')
    capabilities = set(manifest.get('capabilities', []))
    for capability in {'ui.surface', 'height.report', 'state.persist', 'context-menu.register', 'dialog.request'}:
        if capability not in capabilities:
            fail(f'missing capability: {capability}')
    print('WORLD_TIME_SPACE_PACKAGE_VALIDATION PASS')
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
