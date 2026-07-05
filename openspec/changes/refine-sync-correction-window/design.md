## Context

Inputs have `enableAt`, but that value can mean different things:

- mechanic-start input: opens when a cast begins and should be answered before the cast resolves
- post-start input: opens at or after the mechanic resolves and may be answered shortly after

The current synchronizer only sees the input and applies one fixed delay window.

## Approach

- Build input timing metadata from the timeline config in `TimelineSynchronizer`.
- If an input's `enableAt` matches its mechanic `start`, set latest expected time to the mechanic `resolve`.
- Otherwise set latest expected time to `enableAt + maxInputDelaySeconds`.
- Preserve the existing early-input positive correction check against `enableAt`.

## Risks

- Inputs configured with a wrong `enableAt` relative to their mechanic start will get the wrong sync window. This is acceptable because the timeline data owns that semantic distinction.
