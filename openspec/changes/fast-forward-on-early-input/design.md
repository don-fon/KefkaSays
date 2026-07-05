## Context

`TimelineSynchronizer.CalculateCorrection` currently clamps early positive corrections by `maxCorrectionPerInputSeconds`, then `FightClock.ScheduleCorrection` applies them smoothly. For early user input, this leaves the overlay behind the player's observed mechanic.

## Approach

- Expose the input sync anchor from `TimelineSynchronizer`.
- Add `IFightClock.FastForwardTo(TimeSpan logicalTime)`.
- When an accepted input's observed logical time is earlier than its anchor, start/release hold as needed and fast-forward the clock to the anchor.
- Do not count fast-forward against smooth correction totals; it is a hard synchronization signal from user input.

## Risks

- A mistaken early input can jump the timeline forward. This is mitigated by existing early-input reset for one or two inputs and by the fact that inputs are only available inside configured early windows.
