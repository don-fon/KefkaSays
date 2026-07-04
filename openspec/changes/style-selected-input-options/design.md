## Context

Accepted inputs already store `InputSide`, but mechanic display state currently exposes only the recorded raw value. The WPF button style can bind to per-button selected state once the selected side is carried through core display state and view models.

## Goals / Non-Goals

**Goals:**
- Show a distinct selected style on the option button that was chosen.
- Keep active input highlight separate from completed selection styling.
- Preserve existing mouse and keyboard submission behavior.

**Non-Goals:**
- No undo or editing behavior.
- No changes to session log schema.
- No changes to output rule evaluation.

## Decisions

- Add `SelectedSide` to `InputRowState` so core display state remains framework-independent.
- Add `IsLeftSelected` and `IsRightSelected` to `InputRowViewModel`.
- Bind each button's `Tag` to its selected state and use button style triggers for the selected appearance.

## Risks / Trade-offs

- The selected style and disabled state both apply to completed rows; mitigation: style triggers keep selected buttons more visible than ordinary disabled buttons while still disabling commands.
