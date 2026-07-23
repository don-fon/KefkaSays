## Why

The correction limit and smoothing settings add configuration complexity, but the desired behavior is direct correction when an input proves the timeline is off.

## What Changes

- Remove per-input correction limit, total correction limit, and correction speed from timeline config.
- Apply each calculated correction immediately.
- Keep existing sync enablement and input delay window behavior.

## Impact

- Affects timeline config schema, clock correction behavior, synchronizer logic, and tests.
