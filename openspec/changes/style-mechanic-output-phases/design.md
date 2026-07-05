## Context

Mechanic card state currently exposes progress and resolved flags, while output state exposes progress and trigger status. WPF styles infer little from those values, and output lists can contain overlapping entries with no clear phase emphasis.

## Goals / Non-Goals

**Goals:**
- Compute phase state in core services using timeline time.
- Expose phase state through App view models as stable string values for WPF triggers.
- Make current output entries visually strongest, upcoming moderate, and past subdued.

**Non-Goals:**
- No animation system.
- No configuration fields for phase thresholds.
- No changes to output rules or input behavior.

## Decisions

- Add `DisplayPhase` enum with `Upcoming`, `Current`, and `Past`.
- Mechanic card phase:
  - `Upcoming`: logical time before mechanic start.
  - `Current`: logical time from start until resolve.
  - `Current`: logical time at or after resolve while the mechanic still has an enabled incomplete input.
  - `Past`: logical time at or after resolve once all enabled mechanic inputs have been completed.
- Mechanic card retention:
  - Keep the normal resolve-based retention for mechanics with no pending input.
  - If an enabled mechanic input is still incomplete after resolve, keep the card visible until that input is completed.
  - If the last mechanic input is completed after resolve, retain the card until `last completion time + mechanicKeepAfterSeconds`.
- Output item phase:
  - `Upcoming`: logical time before output target.
  - `Current`: logical time from target until one second after target.
  - `Past`: logical time after the one-second current window while still retained.
- Bind WPF `Tag` values to phase strings and use style triggers for phase-specific visuals.

## Risks / Trade-offs

- The output current window is intentionally short for instant mechanics; mitigation: retained entries still show as past, while the current one is visually dominant.
