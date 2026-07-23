## Why

Recent feature work left several implementation remnants: keyboard hook callbacks can indirectly run logging work, obsolete sync-correction paths remain after time correction was simplified, unused early UI files are still compiled, and validation scripts only check an old change id.

## What Changes

- Dispatch global hotkey submissions out of the low-level hook callback before running business/logging work.
- Remove obsolete smooth/scheduled correction code paths and keep only start/early-input fast-forward behavior.
- Remove unused debug/settings windows and small dead code.
- Update scripts and tests to reflect the current structure.

## Impact

- Affected specs: overlay-shell, input-clock-sync, testability
- Affected code: App startup, input services, clock/synchronizer, tests, scripts
