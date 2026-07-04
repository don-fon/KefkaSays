## Context

`OutputLifecycleTracker.GetVisibleOutputs` already returns all visible outputs. `OutputRegionViewModel.Refresh` discards all but the last output, and the XAML binds to a single progress/text pair.

## Goals / Non-Goals

**Goals:**
- Display every currently visible output in the bottom-right region.
- Keep each output's progress independent.
- Keep output region non-interactive.

**Non-Goals:**
- No new output sorting rules beyond tracker order.
- No core output lifecycle changes.
- No scrolling or paging in this change.

## Decisions

- Add `OutputItemViewModel` with `OutputId`, `Text`, and `Progress`.
- Store visible items in an `ObservableCollection` and rebuild it on refresh.
- Render with an `ItemsControl`, one compact item per visible output.

## Risks / Trade-offs

- More visible outputs can consume vertical space; mitigation: item styling is compact and the output quadrant height was already increased.
