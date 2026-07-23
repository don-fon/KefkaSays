## Why

Session logs show `SessionEnded` is written, but the Windows process can remain alive. Multiple lingering instances then all process output events and duplicate game text messages.

## What Changes

- Force the current process to terminate after normal shutdown cleanup has completed.
- On startup, terminate older running `KefkaSays.App` processes launched from the same executable path.
- Do not use a single-instance mutex, so a stale process cannot block future launches.

## Impact

- Affects app startup and shutdown lifecycle.
- Reduces duplicate TXT output caused by multiple lingering instances.
