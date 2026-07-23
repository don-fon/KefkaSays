## Context

Mechanic cards currently render a title, progress, and input rows. The timeline config has no durable way to associate mechanics with buff icons.

## Goals / Non-Goals

**Goals:**
- Keep buff icon configuration simple: top-level id-to-path map and per-mechanic id list.
- Keep core state framework-independent by exposing icon ids and paths only.
- Render icons compactly after the mechanic title.
- Copy repository asset files to App output so relative paths work at runtime.

**Non-Goals:**
- No conditional icon display.
- No icon duration or show source fields.
- No countdowns, stacks, or buff timers.

## Decisions

- Use `TimelineConfig.BuffIcons` as `Dictionary<string, string>`.
- Use `MechanicConfig.Buffs` and `OutputConfig.Buffs` as `List<string>`.
- Add `MechanicBuffIconState(Id, IconPath)`.
- Add `OutputBuffIconState(Id, IconPath)`.
- `TimelineDisplayService` resolves each configured buff id to its configured icon path.
- `OutputLifecycleTracker` resolves each configured output buff id to its configured icon path.
- Validation rejects unknown buff ids, empty paths, and rooted/absolute paths.
- WPF binds `Image.Source` to the path exposed by the view model.

## Risks / Trade-offs

- Relative paths must exist in the running output directory. Mitigation: App project copies `Assets/Buffs/**/*` when present.
- First version does not support conditional icons. This keeps timeline authoring and rendering predictable for the initial implementation.
