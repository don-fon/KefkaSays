## Why

The overlay should return to its armed initial state automatically after a run ends, and it should recover from accidental early hotkey presses without requiring manual reset.

## What Changes

- Add core input-clock-sync policy evaluation.
- Reset after the configured timeline has fully ended.
- Reset when only the first one or two inputs have been accepted and no further input arrives for 30 seconds.
- Wire App refresh ticks to apply the reset and refresh all regions.

## Capabilities

### New Capabilities
- `input-clock-sync`: The session automatically resets after completion or early-input inactivity.

## Impact

- Affects core reset policy, App timer coordination, output lifecycle reset, and tests.
