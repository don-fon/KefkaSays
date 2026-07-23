## Why

Manual testing and live use need a quick way to restart the timeline state without closing and reopening the overlay.

## What Changes

- Add a compact reset button to the overlay shell controls.
- Route manual reset through the existing reset path so inputs, clock, sync state, and output lifecycle state are cleared together.
- Keep the existing 2x2 overlay region layout unchanged.

## Impact

- Affects WPF shell chrome and startup wiring.
- Adds a manual reset reason for logs.
