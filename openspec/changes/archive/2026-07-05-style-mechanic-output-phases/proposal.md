## Why

Upcoming, current, and past mechanics currently share similar visual treatment. When multiple output entries overlap in the bottom-right region, the current priority can be hard to see.

## What Changes

- Add framework-independent phase state for mechanic cards and output items.
- Style upcoming, current, and past mechanic cards differently.
- Style upcoming, current, and past output items differently, with the current output receiving the strongest emphasis.
- Add focused tests for phase calculation and view-model phase exposure.

## Capabilities

### New Capabilities
- `mechanic-region-display`: Mechanic cards expose and render distinct upcoming/current/past phase styles.
- `output-region-display`: Output entries expose and render distinct upcoming/current/past phase styles, with current entries prioritized visually.

### Modified Capabilities
- None.

## Impact

- Affects core display state, output lifecycle state, WPF view models, XAML styles, and focused tests.
- No changes to input ordering, output rule evaluation, or timeline configuration.
