## Why

Some right-bottom output events are naturally paired as a start and resolve moment, such as chaos fire/water placement to resolution and thunder/ice omen to resolution. Showing them as separate instant outputs makes the progression harder to scan.

## What Changes

- Allow output entries to use `start` and `resolve` with a `title` instead of an instant `at`.
- Render span outputs in the output region with a progress bar and title.
- Keep instant outputs compatible with the existing `at` format.
- Merge paired timeline outputs into span outputs where appropriate.

## Capabilities

### New Capabilities
- `output-region-display`: Right-bottom outputs can represent a timed span from start to resolve.

## Impact

- Affects timeline config model/validation, output lifecycle state, output region view models/XAML, official timeline config, and focused tests.
