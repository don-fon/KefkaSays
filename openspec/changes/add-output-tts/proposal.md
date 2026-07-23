## Why

Output callouts are time-sensitive and should be audible without requiring the player to read the overlay.

## What Changes

- Add output TTS playback for triggered output events.
- Allow timeline config to exclude specific output ids from TTS.
- Enable TTS for the official timeline while excluding `output-0148-thunder-ice`.

## Impact

- Affects timeline config schema, app output refresh flow, and Windows app services.
