from __future__ import annotations

import argparse
import hashlib
import json
import shutil
import zipfile
from pathlib import Path


def sha256(path: Path) -> str:
    h = hashlib.sha256()
    with path.open('rb') as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b''):
            h.update(chunk)
    return h.hexdigest()


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument('--repo-root', default='.')
    parser.add_argument('--output-dir', required=True)
    args = parser.parse_args()
    root = Path(args.repo_root).resolve()
    output = Path(args.output_dir).resolve()
    output.mkdir(parents=True, exist_ok=True)
    project = root / 'src/KRDesktopHub.Widget.WorldTimeSpace'
    release = project / 'bin/Release/net10.0-windows'
    framework_release = root / 'src/KRDesktopHub.WidgetFramework/bin/Release/net10.0-windows'
    manifest = project / 'manifest.json'
    files = {
        'manifest.json': manifest,
        'KRDesktopHub.Widget.WorldTimeSpace.dll': release / 'KRDesktopHub.Widget.WorldTimeSpace.dll',
        'KRDesktopHub.WidgetFramework.dll': framework_release / 'KRDesktopHub.WidgetFramework.dll',
    }
    for name, path in files.items():
        if not path.is_file():
            raise SystemExit(f'MISSING PACKAGE INPUT: {name}: {path}')
    package = output / 'kr.world-time-space-0.1.0.krwidget.zip'
    if package.exists():
        package.unlink()
    with zipfile.ZipFile(package, 'w', compression=zipfile.ZIP_DEFLATED) as archive:
        for name, path in files.items():
            archive.write(path, name)
    digest = sha256(package)
    sidecar = package.with_suffix(package.suffix + '.sha256.txt')
    sidecar.write_text(f'{digest}  {package.name}\n', encoding='ascii', newline='\n')
    print(f'PACKAGE: {package}')
    print(f'SHA-256: {digest}')
    print(f'SIDECAR: {sidecar}')
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
