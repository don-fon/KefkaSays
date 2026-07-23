## Why

Game text output is enabled in the published config, but the session log does not record output text attempts, skips, successes, or failures. The current text sender also injects Unicode keyboard input directly, which can be ignored by games even when Enter key events work.

## What Changes

- Record game text output attempts and failures in session logs.
- Stop swallowing game text send exceptions without diagnostics.
- Send configured `text` operations through clipboard paste plus keyboard input so games receive ordinary paste commands.

## Impact

- Affects game text output implementation and logging.
- Adds focused app tests for diagnostics.
