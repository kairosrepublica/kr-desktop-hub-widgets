# World Time-Space Widget 0.4.7 — Validation Notes

Static checks before publication package:

- Source package structure exists.
- Root-level builder exists inside the widget folder.
- `manifest.json` package version is `0.4.7`.
- `preferred_expanded_height_dip` is `286`.
- Required capabilities remain `ui.surface`, `height.report`, and `network.read`.
- Map asset exists.
- Contract snapshot exists.
- No direct `HttpClient` use in widget source.

Not verified by this publication package:

- Windows WPF live rendering.
- CoreHost install behavior.
- Runtime visual confirmation after publication.
