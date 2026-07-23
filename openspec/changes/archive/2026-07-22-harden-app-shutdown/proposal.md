## Why

Users still see `KefkaSays.App` processes holding published binaries after the overlay UI is closed. Multiple stale instances also make publish/build fail because loaded DLLs remain locked.

## What Changes

- Prevent multiple app instances from running at the same time.
- Harden shutdown so close exits the process after cleanup.
- Keep existing cleanup for input hooks, timers, TTS, and session logs.

## Impact

- Affects WPF app startup and shutdown lifecycle.
- Adds app structure tests for single-instance and hard-exit behavior.
