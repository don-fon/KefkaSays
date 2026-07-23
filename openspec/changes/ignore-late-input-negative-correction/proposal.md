## Why

After the timeline was changed to keep advancing while inputs are missing, late input submission can still schedule a negative sync correction. Because the clock never moves backward, that negative correction appears as a short progress freeze.

## What Changes

- Stop scheduling negative time corrections for late submitted inputs.
- Keep early input fast-forward behavior.
- Keep missing inputs available for later submission while time continues.

## Impact

- Affects input synchronization behavior and focused clock tests.
