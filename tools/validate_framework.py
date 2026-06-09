from __future__ import annotations

import argparse
import hashlib
import json
import re
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path

try:
    import yaml
except ImportError:
    yaml = None

ROOT = Path(__file__).resolve().parents[1]
MANIFEST_PATH = ROOT / "PUBLIC_PAYLOAD_MANIFEST.json"

REQUIRED_FILES = [
    ".github/workflows/validate.yml",
    "README.md",
    "ROADMAP.md",
    "CHANGELOG.md",
    "KRDesktopHub.Widgets.sln",
    "src/KRDesktopHub.WidgetFramework/Contracts/IWidgetSelfActionSink.cs",
    "src/KRDesktopHub.WidgetFramework/Contracts/WidgetSurfaceMountContext.cs",
    "src/KRDesktopHub.WidgetFramework/Layout/WidgetFrameHeightPolicy.cs",
    "src/KRDesktopHub.WidgetFramework/Presentation/WidgetFrameOptions.cs",
    "src/KRDesktopHub.WidgetFramework/Presentation/WidgetFrame.xaml",
    "src/KRDesktopHub.WidgetFramework/Presentation/WidgetFrame.xaml.cs",
    "src/KRDesktopHub.WidgetFramework.PreviewShell/MainWindow.xaml",
    "src/KRDesktopHub.WidgetFramework.PreviewShell/MainWindow.xaml.cs",
    "tests/KRDesktopHub.WidgetFramework.PolicyTests/Program.cs",
    "docs/framework/KRDesktopHub_WidgetFrame_Widget_Developer_Handbook_v1.0.md",
]

FORBIDDEN_TEXT = [
    "".join(["C:", "\\", "Users", "\\"]),
    "".join(["_KR", "_Engineering", "_Codex"]),
    "".join(["KREC", "_AUTHORITY", "_PACK", "_ID"]),
    "".join(["github", "_pat_"]),
    "".join(["gh", "p_"]),
    "".join(["BEGIN ", "PRIVATE ", "KEY"]),
]

REQUIRED_MARKERS = {
    "src/KRDesktopHub.WidgetFramework/Presentation/WidgetFrame.xaml.cs": [
        "RequestCollapsedState",
        "RequestCloseSelf",
        "Visibility.Collapsed",
        "WidgetFrameHeightPolicy.Resolve",
        "BodyPresenter.DesiredSize.Height",
    ],
    "src/KRDesktopHub.WidgetFramework/Presentation/WidgetFrame.xaml": [
        "CollapseButton_OnClick",
        "CloseButton_OnClick",
        "BodyPresenter_OnSizeChanged",
    ],
    "src/KRDesktopHub.WidgetFramework.PreviewShell/MainWindow.xaml.cs": [
        "MountSample",
        "PreviewWidgetSelfActionSink",
        "RunAutomatedSmokeReplay",
    ],
    "src/KRDesktopHub.WidgetFramework.PreviewShell/App.xaml.cs": [
        "--smoke-test",
        "--smoke-result",
        "RunAutomatedSmokeReplay",
    ],
    "docs/framework/KRDesktopHub_WidgetFrame_Widget_Developer_Handbook_v1.0.md": [
        "RequestCloseSelf()",
        "manifest_schema_version",
        "IWidgetHostIntegrationContext",
        "non-activating tray surface",
        "thin host adapter",
        "Do not falsely report",
    ],
}


def fail(message: str) -> None:
    raise SystemExit(f"FAIL: {message}")


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def run(args: list[str], cwd: Path) -> subprocess.CompletedProcess[str]:
    return subprocess.run(args, cwd=cwd, text=True, capture_output=True, check=False)


def load_manifest_entries() -> dict[str, str]:
    if not MANIFEST_PATH.is_file():
        fail("PUBLIC_PAYLOAD_MANIFEST.json is missing")
    data = json.loads(MANIFEST_PATH.read_text(encoding="utf-8"))
    raw_entries = data.get("files")
    if not isinstance(raw_entries, list):
        fail("manifest files list is missing")
    entries: dict[str, str] = {}
    for item in raw_entries:
        if not isinstance(item, dict):
            fail("manifest file entry must be an object")
        rel = item.get("path")
        digest = item.get("sha256")
        if not isinstance(rel, str) or not isinstance(digest, str):
            fail("manifest file entry requires path and sha256 strings")
        if rel in entries:
            fail(f"duplicate manifest path: {rel}")
        path = ROOT / rel
        try:
            path.resolve().relative_to(ROOT.resolve())
        except ValueError:
            fail(f"manifest path escapes repository root: {rel}")
        entries[rel] = digest
    return entries


def public_paths(entries: dict[str, str]) -> list[Path]:
    return [ROOT / rel for rel in sorted(entries)] + [MANIFEST_PATH]


def validate_manifest(entries: dict[str, str], strict_candidate_root: bool) -> None:
    for rel, expected in entries.items():
        path = ROOT / rel
        if not path.is_file():
            fail(f"manifest file missing: {rel}")
        actual = sha256_file(path)
        if actual != expected:
            fail(f"manifest SHA-256 mismatch: {rel}")
    if strict_candidate_root:
        allowed = set(entries) | {"PUBLIC_PAYLOAD_MANIFEST.json"}
        unexpected = [
            path.relative_to(ROOT).as_posix()
            for path in sorted(p for p in ROOT.rglob("*") if p.is_file())
            if path.relative_to(ROOT).as_posix() not in allowed
        ]
        if unexpected:
            fail(f"strict candidate root contains unmanifested files: {unexpected}")


def validate_required_files(entries: dict[str, str]) -> None:
    allowed = set(entries) | {"PUBLIC_PAYLOAD_MANIFEST.json"}
    missing = [rel for rel in REQUIRED_FILES if rel not in allowed or not (ROOT / rel).is_file()]
    if missing:
        fail(f"missing required files: {missing}")


def validate_text_payload(entries: dict[str, str]) -> None:
    for path in public_paths(entries):
        data = path.read_bytes()
        if b"\r\n" in data:
            fail(f"CRLF line ending detected: {path.relative_to(ROOT)}")
        if b"\x00" in data:
            continue
        text = data.decode("utf-8")
        for line_number, line in enumerate(text.splitlines(), start=1):
            if line.rstrip() != line:
                fail(f"trailing whitespace: {path.relative_to(ROOT)}:{line_number}")
        for forbidden in FORBIDDEN_TEXT:
            if forbidden in text:
                fail(f"forbidden public text {forbidden!r}: {path.relative_to(ROOT)}")


def validate_json_xml_yaml(entries: dict[str, str]) -> None:
    for path in public_paths(entries):
        if path.suffix.lower() == ".json":
            json.loads(path.read_text(encoding="utf-8"))
        if path.suffix.lower() in {".csproj", ".props", ".targets", ".xaml"}:
            ET.parse(path)
    workflow = ROOT / ".github/workflows/validate.yml"
    if yaml is not None:
        yaml.safe_load(workflow.read_text(encoding="utf-8"))


def validate_markers(entries: dict[str, str]) -> None:
    for rel, markers in REQUIRED_MARKERS.items():
        text = (ROOT / rel).read_text(encoding="utf-8")
        for marker in markers:
            if marker not in text:
                fail(f"required marker {marker!r} missing from {rel}")
    all_text = "\n".join(
        path.read_text(encoding="utf-8")
        for path in public_paths(entries)
        if path.suffix.lower() in {".md", ".json", ".cs", ".csproj", ".xaml", ".yml"}
    )
    if "Requirements_v0.4" in all_text:
        fail("stale v0.4 requirements reference detected")
    if "RequestClose(string widgetId)" in all_text:
        fail("arbitrary-target close contract detected")
    if "IWidgetHostActionSink" in all_text:
        fail("unscoped host-action sink detected")


def validate_wpf_partial_roots() -> None:
    sample_xaml = (ROOT / "samples/KRDesktopHub.WidgetFramework.SampleWidget/SampleWidgetSurface.xaml").read_text(encoding="utf-8")
    sample_code = (ROOT / "samples/KRDesktopHub.WidgetFramework.SampleWidget/SampleWidgetSurface.xaml.cs").read_text(encoding="utf-8")
    if not sample_xaml.lstrip().startswith("<framework:WidgetContentSurfaceBase"):
        fail("SampleWidgetSurface XAML root must derive from WidgetContentSurfaceBase")
    if "xmlns:framework=\"clr-namespace:KRDesktopHub.WidgetFramework.Presentation;assembly=KRDesktopHub.WidgetFramework\"" not in sample_xaml:
        fail("SampleWidgetSurface XAML framework namespace is missing")
    if "SampleWidgetSurface : WidgetContentSurfaceBase" not in sample_code:
        fail("SampleWidgetSurface code-behind must derive from WidgetContentSurfaceBase")


def validate_preview_shell_nullable_flow_and_initialization() -> None:
    main_xaml = (ROOT / "src/KRDesktopHub.WidgetFramework.PreviewShell/MainWindow.xaml").read_text(encoding="utf-8")
    main_code = (ROOT / "src/KRDesktopHub.WidgetFramework.PreviewShell/MainWindow.xaml.cs").read_text(encoding="utf-8")
    if 'IsSelected="True"' in main_xaml:
        fail("PreviewShell WidthSelector must not trigger SelectionChanged during XAML construction")
    if "WidthSelector.SelectedIndex = 0;" not in main_code:
        fail("PreviewShell must select the baseline width only after InitializeComponent completes")
    if main_code.index("WidthSelector.SelectedIndex = 0;") < main_code.index("InitializeComponent();"):
        fail("PreviewShell baseline width selection must occur after InitializeComponent")
    if "var frame =" not in main_code or "_frame ??" not in main_code:
        fail("PreviewShell smoke replay must freeze a non-null local frame with ?? throw")
    if "Require(_frame is not null" in main_code:
        fail("PreviewShell smoke replay must not rely on a custom assertion for nullable-flow narrowing")
    if re.search(r"\b_frame\.", main_code):
        fail("PreviewShell contains a direct nullable _frame dereference; use a non-null local or ?. instead")
    if "var selfActionSink = new PreviewWidgetSelfActionSink" not in main_code:
        fail("PreviewShell must freeze the mounted self-action sink as a non-null local")
    if re.search(r"\b_selfActionSink\.", main_code):
        fail("PreviewShell contains a direct nullable _selfActionSink dereference; use the local selfActionSink")


def copy_manifest_payload(entries: dict[str, str], destination: Path) -> list[str]:
    whitelist = sorted(entries) + ["PUBLIC_PAYLOAD_MANIFEST.json"]
    for rel in whitelist:
        source = ROOT / rel
        target = destination / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(source, target)
    return whitelist


def validate_git_fixture(entries: dict[str, str]) -> None:
    with tempfile.TemporaryDirectory(prefix="kr-widgets-git-fixture-") as temp_dir:
        repo = Path(temp_dir) / "payload"
        repo.mkdir()
        whitelist = copy_manifest_payload(entries, repo)
        result = run(["git", "init", "-b", "main"], repo)
        if result.returncode != 0:
            fail(result.stderr)
        result = run(["git", "add", "--", *whitelist], repo)
        if result.returncode != 0:
            fail(result.stderr)
        result = run(["git", "diff", "--cached", "--check"], repo)
        if result.returncode != 0:
            fail(f"exact Git whitespace fixture failed: {result.stdout}{result.stderr}")
        bad = repo / "NEGATIVE_TRAILING_WHITESPACE_FIXTURE.md"
        bad.write_text("bad trailing whitespace   \n", encoding="utf-8", newline="\n")
        result = run(["git", "add", "--", bad.name], repo)
        if result.returncode != 0:
            fail(result.stderr)
        result = run(["git", "diff", "--cached", "--check"], repo)
        if result.returncode == 0:
            fail("negative trailing-whitespace fixture was not rejected")



def validate_world_time_space_source() -> None:
    result = run([sys.executable, "tools/validate_world_time_space_source.py"], ROOT)
    if result.returncode != 0:
        fail(result.stdout + result.stderr)
    print(result.stdout.strip())


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument(
        "--strict-candidate-root",
        action="store_true",
        help="Require an extracted public-candidate artifact to contain only manifest-declared files. Do not use this mode for a mixed local workspace.",
    )
    args = parser.parse_args()
    entries = load_manifest_entries()
    validate_manifest(entries, args.strict_candidate_root)
    validate_required_files(entries)
    validate_text_payload(entries)
    validate_json_xml_yaml(entries)
    validate_markers(entries)
    validate_wpf_partial_roots()
    validate_preview_shell_nullable_flow_and_initialization()
    validate_world_time_space_source()
    validate_git_fixture(entries)
    print("STATIC_SCAN PASS: explicit-manifest public scan, JSON/XML/YAML parsing and architecture markers")
    print("REAL_LOCAL_FIXTURE PASS: exact manifest-scoped Git payload accepted")
    print("REAL_LOCAL_FIXTURE PASS: deliberate trailing-whitespace payload rejected")
    if args.strict_candidate_root:
        print("CANDIDATE_ARTIFACT_CLOSURE PASS: extracted public candidate contains only manifest-declared files")
    else:
        print("LOCAL_WORKSPACE_ISOLATION PASS: local untracked files were not enumerated or scanned")
    print("TARGET_RUNTIME_FIXTURE NOT RUN: execute Windows .NET build and PreviewShell replay on the Owner machine")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
