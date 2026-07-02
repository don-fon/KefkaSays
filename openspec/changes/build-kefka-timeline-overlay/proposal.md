## Why

KefkaSays needs a spec-first foundation before implementation so the temporary planning note can be deleted without losing product and engineering requirements. The app must provide a reliable Windows overlay for a fixed combat timeline while keeping game interaction, time estimation, output calculation, and replay testability explicit.

## What Changes

- Build a C#/.NET 10 WPF floating overlay application with four windows for Exdeath, Chaos, Kefka, and final output.
- Load a single validated `Config/timeline.jsonc` containing mechanics, inputs, sync settings, display settings, regions, and output rules.
- Start the logical timeline frozen at `00:15.000`, activate on first valid input, and apply limited smooth correction on later inputs.
- Accept PageUp/PageDown global hotkeys and mouse clicks through the same business input path.
- Display continuous mechanic and output progress bars, active input rows, recorded results, and final action outputs.
- Evaluate `map`, `conditionalMap`, and `literal` output rules, including generated missing-input prompts.
- Write complete session JSONL logs, config snapshots, and support replay from logs.
- Add virtual-time-oriented automated tests for core timeline, input, output, sync, config validation, and replay behavior.

## Capabilities

### New Capabilities

- `overlay-shell`: WPF floating windows, visual regions, mouse transparency, and MVVM presentation boundaries.
- `timeline-config`: JSONC configuration model, validation rules, official timeline data, and visual/config separation.
- `input-clock-sync`: input ordering, shared keyboard/mouse submission, initial freeze/start semantics, and timeline correction.
- `output-rules`: output rule evaluation, final output display semantics, missing-input prompt generation, and output trigger lifecycle.
- `session-log-replay`: session JSONL logging, config snapshots, normal/exception shutdown records, and replay reconstruction.
- `testability`: virtual clocks, focused unit tests, WPF binding checks, key UI automation, and official config validation tests.

### Modified Capabilities

- None.

## Impact

- New application source under `Models/`, `Services/`, `ViewModels/`, `Views/`, `Themes/`, `Config/`, and `Assets/`.
- New test projects under `Tests/`.
- Runtime writes session data under `Logs/Sessions/<session-id>/`.
- Uses Windows-only APIs for WPF and low-level keyboard hook behavior.
