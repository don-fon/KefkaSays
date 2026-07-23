## Why

Closing the overlay can leave the process alive if asynchronous TTS/SAPI work remains active after the WPF UI shuts down.

## What Changes

- Dispose the output TTS service during application exit.
- Cancel pending TTS repeat delays when shutdown starts.
- Stop and release the SAPI COM voice object.
- Keep close button behavior as application shutdown, not just window hiding.

## Impact

- Affects app shutdown lifecycle and TTS service cleanup.
- Adds tests that assert shutdown disposes TTS resources.
