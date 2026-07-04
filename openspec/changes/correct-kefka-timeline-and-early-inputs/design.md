## Context

The application already loads all fight data from `Config/timeline.jsonc`, validates references at startup, and derives mechanic cards and output state from core services. The current timeline data is incomplete for the corrected Kefka sequence and contains unreadable mojibake strings in user-facing fields.

Inputs currently become active at `enableAt` when their global order is next. Output display already uses `display.outputShowBeforeSeconds`, so early output display is primarily a configuration and test concern. Early input availability needs a small data-model extension so the official config can state that an input is visible/usable before the mechanic's exact observation timestamp without changing ordering rules.

## Goals / Non-Goals

**Goals:**
- Make the official timeline cover the corrected sequence from `00:00` through `01:58`.
- Restore readable Chinese mechanic, region, option, and output text in the official config and tests.
- Allow input rows to be enabled before their anchor timestamp via config while preserving the same `SubmitInput` business path.
- Verify official config validation, early input ordering, and corrected output rules.

**Non-Goals:**
- No new UI layout or styling changes.
- No changes to keyboard hook behavior.
- No TTS, image, or replay UI work.
- No automatic guessing of missing inputs.

## Decisions

- Add an optional numeric `earlyEnableSeconds` field to each input. If absent or zero, existing `enableAt` behavior remains unchanged. This keeps old configs compatible while allowing the official config to open inputs earlier.
- Keep `enableAt` as the input's anchor time for ordering, logging, display, and sync correction. Early availability affects whether the current ordered input can be submitted, not the theoretical timing used for correction.
- Use existing instant mechanics with `at` for events that have no cast window and no input, and cast mechanics with `start`/`resolve` for readable progress bars.
- Continue using `display.outputShowBeforeSeconds` for early output display instead of adding per-output early display fields.

## Risks / Trade-offs

- Early input can allow a first valid input before the clock's initial `00:15.000` anchor in wall-clock terms; mitigation: logical time remains frozen at `00:15.000`, so the accepted timestamp and startup semantics remain unchanged.
- More no-input mechanics increase visible card density; mitigation: `maxCardsPerRegion` and show/keep windows still limit what is shown.
- Correcting mojibake strings touches many test literals; mitigation: keep tests focused on readable Chinese and rule behavior rather than broad snapshots.
