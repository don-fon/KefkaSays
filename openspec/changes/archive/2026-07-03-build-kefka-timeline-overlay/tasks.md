## 1. Project Setup

- [x] Create .NET 10 WPF solution and project structure.
- [x] Add CommunityToolkit.Mvvm and test project dependencies.
- [x] Add initial `Config/timeline.jsonc` with official Kefka timeline inputs and outputs.
- [x] Add build/test scripts or document PowerShell commands.

## 2. Configuration

- [x] Implement timeline config models.
- [x] Implement JSONC config loader.
- [x] Implement startup validator for ids, references, times, orders, regions, and output maps.
- [x] Add tests proving official `timeline.jsonc` validates and invalid configs fail clearly.

## 3. Clock, Input, and Synchronization

- [x] Implement replaceable fight clock with frozen `00:15.000` armed state.
- [x] Implement `InputCoordinator.SubmitInput(InputSide side, InputSource source)`.
- [x] Enforce global input order and late-input waiting behavior.
- [x] Implement first-valid-input start sequence.
- [x] Implement bounded smooth time correction.
- [x] Add unit tests for startup freeze, first input, order checks, reset, late input, and sync limits.

## 4. Global and Mouse Input

- [x] Implement `WH_KEYBOARD_LL` PageUp/PageDown adapter.
- [x] Filter key auto-repeat and ignore all other keys.
- [x] Connect keyboard and mouse paths to the shared input coordinator.
- [x] Add tests around repeat filtering and equivalent keyboard/mouse business results.

## 5. Output Rules

- [x] Implement `map`, `conditionalMap`, and `literal` evaluator.
- [x] Generate missing-input prompts from mechanic/input metadata.
- [x] Implement output visibility windows, progress calculation, and one-time trigger tracking.
- [x] Add tests for all official output combinations and missing-input prompts.

## 6. Logging and Replay

- [x] Create session directories with `session.jsonl`, `config.snapshot.jsonc`, and `Screenshots/`.
- [x] Implement append-only JSONL session logging with required fields.
- [x] Log key runtime events and periodic state snapshots.
- [x] Implement normal shutdown and unhandled exception logging.
- [x] Implement replay service reconstructing final inputs and outputs from session artifacts.
- [x] Add replay tests.

## 7. WPF UI

- [x] Create Exdeath, Chaos, Kefka, Output, and Settings windows.
- [x] Implement mechanic and output view models.
- [x] Add WPF resources for continuous bars, active rows, resolved cards, output flash, and fade states.
- [x] Implement draggable/lockable windows, topmost behavior, taskbar hiding, focus avoidance, DPI awareness, and mouse transparency.
- [x] Add focused WPF binding/control tests and minimal UI automation.

## 8. Verification

- [x] Run `openspec validate build-kefka-timeline-overlay --strict --no-interactive`.
- [x] Run build and automated tests.
- [x] Confirm generated logs can be replayed after changing current config.
