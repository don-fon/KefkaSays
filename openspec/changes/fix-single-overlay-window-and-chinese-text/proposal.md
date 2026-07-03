## Why

The implemented overlay shape and text data do not match the intended product: the app should be one floating overlay window with four corner regions, not four independently draggable windows. The official documentation contains readable Chinese, but the initial configuration copied mojibake text into runtime data and tests, so user-facing text renders incorrectly.

## What Changes

- **BREAKING** Replace four independent overlay windows with one borderless, always-on-top WPF overlay window.
- Render Exdeath, Chaos, Kefka, and Output as fixed regions in the single overlay's top-left, top-right, bottom-left, and bottom-right corners.
- Keep non-interactive overlay space mouse-transparent where practical while preserving clickable mechanic option buttons.
- Replace mojibake strings in `Config/timeline.jsonc`, docs-derived tests, and output expectations with valid UTF-8 Chinese.
- Add tests that fail when configured display text contains common mojibake markers such as `鐪`, `鍋`, `鑹`, `鍑`, or replacement characters.
- Add a smoke/structure test proving the app starts one overlay shell rather than four independent role windows.

## Capabilities

### New Capabilities

- None.

### Modified Capabilities

- `overlay-shell`: change the presentation contract from four independent windows to one overlay window with four corner regions.
- `timeline-config`: require runtime display text in the official configuration to be valid readable UTF-8 Chinese.
- `output-rules`: require output expectations and missing-input prompts to use readable Chinese text.
- `testability`: add focused tests for single-window shell structure and text corruption regression.

## Impact

- Updates WPF views/view models and startup composition under `src/KefkaSays.App`.
- Updates `Config/timeline.jsonc`, product docs, OpenSpec tasks, and tests under `tests/`.
- Removes or deprecates role-specific `ExdeathWindow`, `ChaosWindow`, `KefkaWindow`, and `OutputWindow` as independently shown top-level windows.
