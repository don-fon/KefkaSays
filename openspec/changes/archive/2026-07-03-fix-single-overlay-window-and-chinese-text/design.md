## Context

The current implementation follows the previous change artifacts and opens four independent top-level overlay windows. The intended product shape is one WPF overlay shell with four fixed content regions in its corners. The committed runtime configuration also contains mojibake strings even though `docs/product-spec.md` contains readable Chinese text.

## Goals / Non-Goals

**Goals:**

- Replace independently shown role windows with a single top-level overlay window.
- Keep the four logical regions and their view models independent inside the shell.
- Preserve keyboard/mouse input flow through `InputCoordinator.SubmitInput(InputSide side, InputSource source)`.
- Replace corrupted Chinese configuration and expected output strings with readable UTF-8 Chinese.
- Add tests that catch both wrong shell topology and mojibake text regressions.

**Non-Goals:**

- Rebuild the full visual design beyond the corrected single-window topology.
- Change core timeline/input/output business semantics except text values.
- Add pixel-perfect UI automation.

## Decisions

- Use one `OverlayShellWindow` as the only top-level combat overlay window.
  The window hosts a 2x2 grid: Exdeath top-left, Chaos top-right, Kefka bottom-left, and Output bottom-right. This matches the user's required mental model while preserving region-level view models.

- Keep region controls as reusable `UserControl`s rather than separate `Window`s.
  This avoids duplicating XAML while making it mechanically impossible for startup composition to show four independent windows again.

- Keep the output region hit-test disabled and the shell no-activate/topmost/borderless.
  WPF cannot make arbitrary holes fully click-through inside one window without more advanced Win32 region handling. This change keeps the output content non-interactive and preserves option button clicks; deeper per-pixel click-through can be refined separately if needed.

- Treat mojibake as invalid official configuration data.
  Tests will scan configured titles/options/output texts for known corruption markers and replacement characters.

## Risks / Trade-offs

- Single top-level window means non-button transparent areas may still be owned by the overlay until per-region hit-test shaping is refined. Mitigation: keep the shell compact/transparent and output region non-interactive now, then refine Win32 hit-test behavior in a dedicated change if needed.
- The exact Chinese timeline labels may still need domain review. Mitigation: use the readable labels already present in `docs/product-spec.md` and cover them with anti-mojibake tests.
