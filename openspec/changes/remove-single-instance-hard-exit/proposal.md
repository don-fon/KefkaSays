## Why

The single-instance mutex and hard `Environment.Exit` guard introduced to mitigate stale processes can prevent the app from launching again if a stale process remains after the UI closes.

## What Changes

- Remove the single-instance mutex guard.
- Remove the hard process-exit call from `OnExit`.
- Keep normal shutdown cleanup for input hooks, timers, TTS, game text, and session logs.

## Impact

- Restores ability to start a new instance even if an old hidden process is still present.
- Removes overlay shell tests that asserted single-instance/hard-exit behavior.
