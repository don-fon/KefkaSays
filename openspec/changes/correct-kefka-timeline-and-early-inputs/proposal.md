## Why

The default Kefka timeline needs to match the corrected event list, including early mechanics before the first required player observation and later Kefka cast events. Inputs and outputs also need explicit early windows so prompts can be available before the exact mechanic or output timestamp.

## What Changes

- Replace the default `Config/timeline.jsonc` timeline data with the corrected Kefka/Chaos/Exdeath sequence through `01:58`.
- Preserve the existing global input order while updating mechanic titles, start/resolve times, and output labels to readable Chinese.
- Add support for per-input early enable windows so configured inputs can become active before their mechanic timestamp.
- Keep output display ahead of the target time through the existing `display.outputShowBeforeSeconds` setting and verify the corrected outputs appear in advance.
- Update validation and unit tests to cover the corrected official timeline and early input behavior.

## Capabilities

### New Capabilities
- `corrected-timeline-data`: The official timeline configuration contains the corrected Kefka event sequence, readable Chinese display text, and output rules for the listed decision points.
- `early-input-windows`: Timeline input items can opt into an early availability window while retaining ordered input submission.

### Modified Capabilities
- None.

## Impact

- Affects `Config/timeline.jsonc`, timeline config models/loading/validation, input coordination, and focused unit tests.
- No new external dependencies.
- WPF bindings remain unchanged because they already consume core input availability and output display state.
