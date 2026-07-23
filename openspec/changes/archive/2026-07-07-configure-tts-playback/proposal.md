## Why

TTS playback needs runtime-independent tuning for volume, repeat count, and repeat interval so users can adapt callouts to their local audio setup and reaction needs.

## What Changes

- Add `tts.volume`, `tts.repeatCount`, and `tts.repeatIntervalSeconds`.
- Validate the new TTS settings.
- Apply volume to the SAPI voice.
- Use repeat count and repeat interval when speaking output callouts.

## Impact

- Affects timeline config schema, TTS service behavior, Windows SAPI setup, and tests.
