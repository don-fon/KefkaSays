## Why

Clock sync only reacts when an input is submitted. If the next required input never arrives, the timeline keeps advancing even after that input's on-time window has expired.

## What Changes

- Hold the running clock when the current required input is overdue.
- Release the hold when an input is accepted or when no current input is overdue.
- Use the same input sync window metadata as submitted-input correction.

## Impact

- Affects `FightClock`, `InputCoordinator`, and App refresh coordination.
- Adds focused core coverage for missing-input clock hold behavior.
