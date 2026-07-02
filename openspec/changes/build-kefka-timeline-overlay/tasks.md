## 1. Project Setup

- [ ] Create .NET 10 WPF solution and project structure.
- [ ] Add CommunityToolkit.Mvvm and test project dependencies.
- [ ] Add initial `Config/timeline.jsonc` with official Kefka timeline inputs and outputs.
- [ ] Add build/test scripts or document PowerShell commands.

## 2. Configuration

- [ ] Implement timeline config models.
- [ ] Implement JSONC config loader.
- [ ] Implement startup validator for ids, references, times, orders, regions, and output maps.
- [ ] Add tests proving official `timeline.jsonc` validates and invalid configs fail clearly.

## 3. Clock, Input, and Synchronization

- [ ] Implement replaceable fight clock with frozen `00:15.000` armed state.
- [ ] Implement `InputCoordinator.SubmitInput(InputSide side, InputSource source)`.
- [ ] Enforce global input order and late-input waiting behavior.
- [ ] Implement first-valid-input start sequence.
- [ ] Implement bounded smooth time correction.
- [ ] Add unit tests for startup freeze, first input, order checks, reset, late input, and sync limits.

## 4. Global and Mouse Input

- [ ] Implement `WH_KEYBOARD_LL` PageUp/PageDown adapter.
- [ ] Filter key auto-repeat and ignore all other keys.
- [ ] Connect keyboard and mouse paths to the shared input coordinator.
- [ ] Add tests around repeat filtering and equivalent keyboard/mouse business results.

## 5. Output Rules

- [ ] Implement `map`, `conditionalMap`, and `literal` evaluator.
- [ ] Generate missing-input prompts from mechanic/input metadata.
- [ ] Implement output visibility windows, progress calculation, and one-time trigger tracking.
- [ ] Add tests for all official output combinations and missing-input prompts.

## 6. Logging and Replay

- [ ] Create session directories with `session.jsonl`, `config.snapshot.jsonc`, and `Screenshots/`.
- [ ] Implement append-only JSONL session logging with required fields.
- [ ] Log key runtime events and periodic state snapshots.
- [ ] Implement normal shutdown and unhandled exception logging.
- [ ] Implement replay service reconstructing final inputs and outputs from session artifacts.
- [ ] Add replay tests.

## 7. WPF UI

- [ ] Create Exdeath, Chaos, Kefka, Output, and Settings windows.
- [ ] Implement mechanic and output view models.
- [ ] Add WPF resources for continuous bars, active rows, resolved cards, output flash, and fade states.
- [ ] Implement draggable/lockable windows, topmost behavior, taskbar hiding, focus avoidance, DPI awareness, and mouse transparency.
- [ ] Add focused WPF binding/control tests and minimal UI automation.

## 8. Verification

- [ ] Run `openspec validate build-kefka-timeline-overlay --strict --no-interactive`.
- [ ] Run build and automated tests.
- [ ] Confirm generated logs can be replayed after changing current config.
