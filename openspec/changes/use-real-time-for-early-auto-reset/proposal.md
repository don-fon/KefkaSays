## Why

Missing overdue inputs can now hold logical time. The early-input idle reset currently uses logical time, so it may never fire while the clock is held.

## What Changes

- Evaluate early-input idle reset using monotonic elapsed time.
- Keep timeline-complete reset based on logical time.
- Preserve the 30 second threshold for one or two accepted inputs.

## Impact

- Affects `AutoResetService` and App refresh wiring.
- Adds focused tests for reset behavior while logical time is held.
