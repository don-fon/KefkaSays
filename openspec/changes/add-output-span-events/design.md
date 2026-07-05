## Context

The output region previously treated every output as an instant target time. Several timeline items are actually a start/resolve pair and should behave more like a compact cast bar.

## Goals / Non-Goals

**Goals:**
- Support both existing instant outputs and new span outputs.
- Keep span output configuration compact: `title`, `start`, `resolve`, optional `rules`, optional `buffs`.
- Reuse output phase styling and buff icon rendering.

**Non-Goals:**
- No separate start/resolve text fields in this version.
- No animation beyond existing progress binding.
- No changes to mechanic region behavior.

## Decisions

- `OutputConfig` supports either `at` or `start`/`resolve`, but not both.
- Span outputs use `title` for the primary display label.
- Span progress runs from `0` at `start` to `1` at `resolve`.
- Span output phase is upcoming before `start`, current from `start` until `resolve`, and past after `resolve`.
- Instant outputs continue using the existing countdown-style progress and current window.

## Risks / Trade-offs

- Output progress has different meaning for instant versus span outputs. Mitigation: the display remains phase-styled and span outputs have a title, making the distinction visible.
