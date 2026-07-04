## Why

The core output lifecycle can return multiple visible outputs when display windows overlap, but the WPF output region currently shows only the last visible output. This can hide simultaneous or overlapping mechanics in the bottom-right region.

## What Changes

- Replace the single output text/progress view-model state with a visible output item list.
- Render each visible output with its own progress bar and text in the output region.
- Preserve existing output lifecycle and rule evaluation behavior.
- Add App tests for overlapping visible outputs.

## Capabilities

### New Capabilities
- `multi-output-region-display`: The bottom-right output region can display multiple visible output events at the same time.

### Modified Capabilities
- None.

## Impact

- Affects `OutputRegionViewModel`, `OutputRegionControl.xaml`, and App tests.
- No changes to core output calculation are required.
