## Why

TTS needs to warn before the output resolves so players have time to react, and repeated callouts reduce the chance of missing an important output.

## What Changes

- Trigger output TTS before output target/resolve time using `tts.countdownSeconds`.
- Set the official timeline TTS lead time to 6 seconds.
- Speak each triggered output twice.

## Impact

- Affects output lifecycle trigger timing, TTS playback behavior, official timeline config, and tests.
