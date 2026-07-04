## Context

`OutputLifecycleTracker` already derives visibility from `display.outputShowBeforeSeconds` and `display.outputKeepAfterSeconds`. The output region displays whatever entries are present in `config.Outputs`. This change can therefore be implemented as official configuration data plus tests.

## Goals / Non-Goals

**Goals:**
- Set the official output window to 10 seconds before and 5 seconds after output target time.
- Represent non-cast judgement events as literal output lines.
- Keep existing conditional decision outputs in the same target-time entries where appropriate.

**Non-Goals:**
- No new output rule type.
- No UI layout or styling changes.
- No changes to input ordering or sync behavior.

## Decisions

- Use global display settings (`outputShowBeforeSeconds: 10`, `outputKeepAfterSeconds: 5`) rather than per-output fields, matching the existing lifecycle model.
- Add literal rules to existing decision outputs at `01:09`, `01:24`, `01:34`, and `01:48` so event names and decisions appear together.
- Add standalone literal outputs for non-cast events without decisions, such as `01:04`, `01:29`, `01:42`, `01:47`, `01:52`, `01:53`, and `01:58`.

## Risks / Trade-offs

- More simultaneous output entries can appear when windows overlap; mitigation: output region already supports a list of visible outputs, and this is expected for advance awareness.
