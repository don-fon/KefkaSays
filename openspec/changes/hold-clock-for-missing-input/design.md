## Context

`TimelineSynchronizer` can now compute per-input latest expected times, but it is only invoked from `SubmitInput`. Missing inputs do not produce an event, so no correction is scheduled.

## Approach

- Extend `IFightClock` with hold/release methods.
- Add `InputCoordinator.DelayClockForMissingCurrentInput()` for the refresh loop to call.
- When the current input is overdue and the clock is running, hold logical time at the current observed value.
- When an input is accepted, release the hold and adjust the clock baseline so logical time continues from the held value without jumping.

## Risks

- A held clock can make later mechanics appear delayed until the missing input is supplied. This is intentional because the timeline cannot safely infer missing required inputs.
