## Why

Users need a quick runtime control to silence or re-enable output TTS without editing the timeline config or restarting the app.

## What Changes

- Add a compact TTS toggle to the overlay shell.
- Initialize the toggle from `tts.enabled`.
- Route toggle changes to the output TTS service.

## Impact

- Affects overlay shell XAML/code-behind, output TTS service, and app structure tests.
