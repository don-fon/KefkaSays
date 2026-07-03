## Why

The current overlay presents each region as a single active input row with generic `Left`/`Right` buttons, so it does not match the intended timeline tool: option text must live on the buttons, mechanics need visible progress bars, and a region must be able to show surrounding mechanics at the same time. The UI needs a mechanic-card model instead of one current-input label per region.

## What Changes

- Replace one-row region presentation with region-level mechanic card lists.
- Show option text directly on buttons without PageUp/PageDown prefixes.
- Display continuous progress bars for active cast mechanics after the first valid input starts the timeline.
- Allow each boss region to show multiple mechanics at once, including the current/previous and next visible mechanics according to display windows.
- Keep all timeline, card selection, progress, and input-state calculations outside concrete WPF controls.
- Add tests for card visibility, progress movement, active input button text, and multi-card region display.
- Ensure overlay window dragging does not steal clicks from mechanic option buttons.

## Capabilities

### New Capabilities

- None.

### Modified Capabilities

- `overlay-shell`: region UI changes from a single active input row to multiple mechanic cards with buttons inside each card.
- `timeline-config`: display settings drive visible mechanic windows and card count.
- `testability`: tests cover mechanic card generation, progress, and option-button text.

## Impact

- Adds core timeline display projection services/models.
- Reworks `MechanicRegionViewModel` and `MechanicRegionControl`.
- Updates WPF tests and core tests.
- May adjust overlay region sizing so stacked cards fit inside the connected panel.
