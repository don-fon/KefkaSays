## Why

Clock sync currently treats every accepted input as on time until `enableAt + maxInputDelaySeconds`. For inputs that open at mechanic cast start, this hides drift even when the player submits after the mechanic resolves.

## What Changes

- For inputs that open at mechanic start, use the mechanic resolve time as the latest on-time boundary.
- For inputs that open after mechanic start, keep the existing `enableAt + maxInputDelaySeconds` boundary.
- Keep first-input startup behavior and existing per-input/total correction clamps.

## Impact

- Affects `TimelineSynchronizer` and coordinator tests.
- No timeline config shape changes.
