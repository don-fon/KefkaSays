## Overview

Implement KefkaSays as a Windows-only .NET 10 WPF application with a UI shell over testable core services. WPF windows render view models and forward user actions; services own configuration, clock state, input ordering, synchronization, output evaluation, logging, and replay.

## Architecture

The application is organized around these boundaries:

- `Models/`: immutable or simple state/config records such as timeline config, mechanics, input fields, output rules, fight state, and session log events.
- `Services/`: configuration loading/validation, clock abstraction, timeline engine, input coordinator, keyboard hook adapter, synchronizer, output evaluator, session log writer, replay, TTS, and image cache.
- `ViewModels/`: mechanic region/card/input view models, output region view model, and settings state.
- `Views/`: four floating windows and settings window.
- `Themes/`: WPF resources for colors, mechanic cards, input buttons, and output styles.
- `Config/`: the official `timeline.jsonc`.
- `Tests/`: unit, WPF binding/control, UI automation, and replay tests.

## Core Flow

1. Load `Config/timeline.jsonc` using a JSONC-capable loader.
2. Validate ids, regions, times, rule references, order, and top-level settings.
3. Create a session directory, snapshot config, and write `SessionStarted`.
4. Initialize fight state at frozen `00:15.000`.
5. Start WPF windows and global input service.
6. Keyboard/mouse actions call `InputCoordinator.SubmitInput(InputSide side, InputSource source)`.
7. The input coordinator validates active order, records accepted/rejected input, starts clock on first valid input, requests sync correction when applicable, and logs the event.
8. Timeline engine updates mechanic/output view state from logical time.
9. Output rule evaluator returns final action text or generated missing-input prompts.
10. Session log writer records state transitions and periodic snapshots.

## Configuration Validation

Validation blocks startup for:

- duplicate mechanic ids or input ids,
- unknown regions,
- invalid time format or impossible cast windows,
- duplicate or nonpositive input order,
- output rules referencing unknown input ids,
- output rules with missing map entries for configured option values,
- missing required top-level settings,
- visual-only settings placed in timeline configuration when detectable.

## Clock and Synchronization

Use an `IFightClock` or equivalent abstraction backed by real monotonic time in production and virtual time in tests. The exposed logical time starts at the configured initial time and remains frozen in `Armed`.

The first accepted input records `00:15.000` and starts the timer. Later accepted inputs can schedule correction through `TimelineSynchronizer`. The synchronizer calculates drift only outside `[anchorTime, anchorTime + maxInputDelaySeconds]`, clamps per-input and total correction, and applies it smoothly at `correctionSpeedPerSecond` without moving logical time backward.

## Input

`GlobalInputService` wraps `WH_KEYBOARD_LL`, recognizes only configured PageUp/PageDown keys, filters auto-repeat, and publishes lightweight events. It does not mutate view models, write files, or make rule decisions.

Mechanic option buttons call the same coordinator with `InputSource.Mouse`. The coordinator is the only business entry point for accepting, rejecting, undoing, and logging inputs.

## Output Evaluation

Represent output rules as typed models or discriminated records for `map`, `conditionalMap`, and `literal`. Evaluation returns a list of display lines. Missing values are not configured per rule; the evaluator uses config metadata to generate `缺少输入：<mechanic title>（<left> / <right>）`.

Output display state is time-window based. Each output becomes visible before target time, progress shrinks to zero at target time, trigger effects/logging happen once, and the output remains visible for the configured retention duration.

## Logging and Replay

Session logging is append-only JSONL. Use a monotonic sequence number and flush on critical events. `config.snapshot.jsonc` is copied before session progression so replay is stable across future config edits.

Replay reads the config snapshot and session log, applies accepted input and state events in order, and reconstructs final inputs and outputs for tests and review.

## UI Design

Use four separate WPF windows for predictable placement and mouse transparency. Keep output fully click-through. Mechanic windows have interactive option button regions while non-interactive transparent areas avoid blocking the game during normal play.

Continuous progress bars and visual states come from WPF styles/resources, not config. View models expose semantic states such as active, resolved, waiting, output-visible, and output-triggered.

## Testing Strategy

Unit tests focus on services and models with virtual time. WPF tests verify binding and visual-state mapping without pixel-perfect screenshots. UI automation covers startup, active option click, hotkey submission where feasible, and reset. Replay tests prove log reconstructability from session artifacts.

## Risks

- `net10.0-windows` availability depends on local SDK installation; project setup should fail clearly if the SDK is absent.
- Low-level keyboard hooks require careful thread and lifetime handling; keep hook callbacks small and observable through tests around the adapter boundary.
- Mouse transparency in WPF overlays can be subtle; implement and verify window style changes separately from business logic.
