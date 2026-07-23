## Why

Overlay size and transparency are user-facing preferences and should be adjustable from the timeline config without recompiling.

## What Changes

- Add `display.overlayWidth`, `display.overlayHeight`, and `display.overlayOpacity`.
- Apply those values when the overlay shell is created.
- Validate dimensions and opacity.

## Impact

- Affects timeline config schema, official timeline config, overlay shell construction, and tests.
