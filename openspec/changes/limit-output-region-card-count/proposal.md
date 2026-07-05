## Why

The output region can show more than two overlapping mechanic outputs. The quadrant does not have enough vertical space for that many entries, especially when buff icons are present.

## What Changes

- Limit visible output cards with the existing `display.maxCardsPerRegion` setting.
- When more outputs are visible than the region can fit, prefer current outputs, then upcoming outputs, then past outputs.
- Preserve chronological display order after selecting the highest-priority outputs.

## Impact

- Affects `OutputLifecycleTracker` and output region tests.
- No timeline config shape changes.
