## Why

Mechanic regions currently show internal accepted-input feedback such as `exdeath2-truth: false`. That text is useful for debugging but should not appear in the player overlay.

## What Changes

- Remove the visible mechanic-region last input result text from the overlay.
- Preserve input submission, state storage, logging, and output-rule behavior.
- Update view-model tests so they assert state changes instead of debug text.

## Capabilities

### New Capabilities
- `mechanic-region-clean-display`: Mechanic regions display mechanic cards and input controls without exposing internal input ids or raw values.

### Modified Capabilities
- None.

## Impact

- Affects `MechanicRegionViewModel`, `MechanicRegionControl.xaml`, and focused App tests.
- No configuration or core business rule changes.
