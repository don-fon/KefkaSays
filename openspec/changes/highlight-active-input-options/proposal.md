## Why

Players need to identify the currently accepted input quickly while watching the fight. Disabled buttons alone are not enough to make the active PageUp/PageDown choices stand out.

## What Changes

- Add a distinct visual highlight for option buttons on the current active input row.
- Keep inactive and completed input rows subdued and disabled.
- Preserve existing keyboard/mouse submission behavior.
- Add focused App tests that verify active input rows expose a highlight state.

## Capabilities

### New Capabilities
- `active-input-option-highlight`: Mechanic option buttons visually highlight when their input row is currently actionable.

### Modified Capabilities
- None.

## Impact

- Affects mechanic input row view-model state and WPF button styling.
- No core timeline or input ordering changes.
