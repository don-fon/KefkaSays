## Why

After an input is submitted, the chosen option should remain visually identifiable. The current active highlight only indicates what can be pressed now, not what was previously selected.

## What Changes

- Track which side of a completed input row was selected in display state.
- Expose left/right selected state to the mechanic input row view model.
- Add a selected option visual style distinct from the active-input highlight.
- Add focused tests for selected side state.

## Capabilities

### New Capabilities
- `selected-input-option-style`: Completed input rows visually distinguish the selected option from the unselected option.

### Modified Capabilities
- None.

## Impact

- Affects timeline display state, mechanic input row view models, WPF button styling, and focused tests.
- No changes to input ordering or output rules.
