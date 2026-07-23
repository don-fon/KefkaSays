## Why

Game text output currently has only a config switch. Users need to temporarily enable or disable it during a run without editing and reloading the timeline config.

## What Changes

- Add a compact overlay toggle for game text output.
- Initialize the toggle from `gameText.enabled`.
- Update `OutputGameTextService.IsEnabled` when the toggle changes.

## Impact

- Affects overlay shell chrome and app startup wiring.
- Adds app structure tests.
