## Context

`MechanicRegionViewModel` stores `LastResultText` and `MechanicRegionControl` renders it as a caption below the card list. The value is set from accepted input ids and raw values, so it can show internal state such as `exdeath2-truth: false`.

## Goals / Non-Goals

**Goals:**
- Remove the visible debug-style input result text from mechanic regions.
- Keep input submission behavior and tests focused on recorded state.

**Non-Goals:**
- No changes to session logging.
- No changes to output calculation.
- No redesign of mechanic cards or buttons.

## Decisions

- Remove the `LastResultText` property and caption binding rather than hiding it with an empty string. This eliminates the debug display path entirely.
- Keep mouse command behavior unchanged: it still calls the shared submission service and refreshes cards.

## Risks / Trade-offs

- Losing the visible debug text removes quick manual confirmation for developers; mitigation: tests and session logs still confirm accepted input state.
