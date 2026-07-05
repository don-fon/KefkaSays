## Why

Inputs can be accepted during their early-enable window before `enableAt`. If the user submits such an input, that is evidence the corresponding cast or mechanic has already started. The current smooth bounded correction can be too small and too slow to reflect that.

## What Changes

- Immediately fast-forward logical time to the input sync anchor when an accepted input arrives before that anchor.
- Keep late-input correction smooth and bounded.
- Apply this behavior to first and later accepted inputs.

## Impact

- Affects `FightClock`, `TimelineSynchronizer`, and `InputCoordinator`.
- Adds focused clock/input tests.
