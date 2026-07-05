## Context

Auto reset has two separate semantics:

- timeline completion: depends on logical timeline time
- early-input idle: depends on real user inactivity

The second case should not use logical time because logical time can be delayed by missing-input hold behavior.

## Approach

- Pass monotonic elapsed time into `AutoResetService.Evaluate`.
- Track the monotonic time when the accepted input count changes.
- For input counts 1 or 2, reset when monotonic idle exceeds 30 seconds.
- Reset the internal idle tracker when the fight state is not running or has no accepted inputs.

## Risks

- If a session resumes from a pre-populated state, the idle timer starts from the first evaluation. The app currently starts with empty state, so this is acceptable.
