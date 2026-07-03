## 1. Specification Alignment

- [x] 1.1 Update product documentation and change specs to describe one overlay shell with four corner regions.
- [x] 1.2 Validate the OpenSpec change strictly before implementation.

## 2. Text Data Repair

- [x] 2.1 Replace mojibake strings in `Config/timeline.jsonc` with readable UTF-8 Chinese.
- [x] 2.2 Update output/config tests to assert readable Chinese and reject mojibake markers.

## 3. Single Window Overlay

- [x] 3.1 Replace role-specific top-level windows with reusable region controls hosted by one `OverlayShellWindow`.
- [x] 3.2 Update app startup composition to show exactly one overlay shell.
- [x] 3.3 Preserve no-activate, topmost, taskbar-hidden, DPI-aware, lockable, and output non-interactive behavior.

## 4. Verification

- [x] 4.1 Add WPF shell structure tests for one top-level shell containing four regions.
- [x] 4.2 Run `openspec validate fix-single-overlay-window-and-chinese-text --strict --no-interactive`.
- [x] 4.3 Run build and automated tests.
- [x] 4.4 Start the app once to verify it launches as a single overlay shell.
- [x] 4.5 Verify the four regions are a contiguous 2x2 panel with no shell grid gaps.
