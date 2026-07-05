## Context

Input reset is currently manual through `InputCoordinator.Reset()`. The App refresh timer already centralizes periodic UI refresh, making it a natural place to ask core policy whether the session should reset.

## Goals / Non-Goals

**Goals:**
- Keep reset decision logic independent of WPF controls.
- Reset output trigger lifecycle along with input/clock state.
- Avoid guessing missing inputs; accidental early-input reset only applies while accepted input count is one or two.

**Non-Goals:**
- No user-configurable reset timings in this version.
- No reset countdown UI.
- No changes to hotkey filtering.

## Decisions

- Add `AutoResetService` in Core.
- End-of-timeline reset time is the latest mechanic resolve/at or output target/resolve plus the relevant keep-after window.
- Early accidental reset triggers when the clock is running, accepted input count is one or two, and logical time is more than 30 seconds after the last accepted input.
- `InputSubmissionService.ResetAsync(reason)` wraps coordinator reset and logs the reset event.
- App timer applies reset before refreshing view models and calls `OutputLifecycleTracker.Reset()`.

## Risks / Trade-offs

- A fixed 30-second threshold may need tuning later. It is intentionally hardcoded for the first pass because the requested behavior is specific.
