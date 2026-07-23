# Repository Rules

This repository is developed on Windows with PowerShell as the default shell.

## Workflow

- Use OpenSpec for feature development. Before implementation, create or update an OpenSpec change under `openspec/changes/<change-id>/`.
- Keep `proposal.md`, `specs/**/spec.md`, `design.md`, and `tasks.md` aligned before writing application code.
- Validate OpenSpec changes with `openspec validate <change-id> --strict --no-interactive` before implementation and before commits that change specs.
- When a change is completed, merge its spec deltas into the canonical specs under `openspec/specs/` before moving the change into `openspec/changes/archive/`.
- Keep `openspec/specs/` non-empty and current; archived changes are history, not the source of truth for current behavior.
- Reuse existing canonical capabilities when possible. Do not create near-duplicate specs for the same behavior area; merge related requirements into the existing capability instead.
- The scratch file `1.md` is temporary. Do not depend on it as the durable source of truth; preserve requirements in `docs/` and `openspec/`.
- Commit completed repository changes to git unless the user explicitly asks not to commit.

## Product Constraints

- Build a Windows desktop floating overlay in C#, .NET 10, and WPF.
- Keep business logic, timeline state, input coordination, output rules, replay, and logging independent from concrete WPF controls.
- Keyboard and mouse input must enter the same business method: `SubmitInput(InputSide side, InputSource source)`.
- The global keyboard hook must stay lightweight: only handle PageUp/PageDown, ignore repeats, do not update UI directly, and do not write files from the hook callback.
- The timeline starts frozen at `00:15.000` and only starts after the first valid input.
- Missing inputs must never be guessed. Output rules must show generated missing-input prompts when referenced values are absent.
- Use replaceable clocks and virtual time in core tests.

## Validation Expectations

- Run focused unit tests for clock, input ordering, output rules, sync correction, config validation, and session replay.
- Prefer default test/build output paths. Do not create a new unique `--artifacts-path` for each validation run unless isolation is specifically needed.
- Keep the official `Config/timeline.jsonc` valid through automated tests.
- UI automation should cover key workflows only; strict pixel comparison is not required.
