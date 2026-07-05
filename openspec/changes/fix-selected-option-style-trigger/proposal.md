## Why

Selected input option styling is not reliably appearing because the WPF trigger compares `Button.Tag` as an object value while the binding supplies a boolean. The selected state needs a deterministic trigger value.

## What Changes

- Expose explicit selected option visual state strings from the input row view model.
- Bind option button `Tag` to those state strings.
- Update selected-style triggers to match the `Selected` string.
- Add focused tests that verify selected visual state values.

## Capabilities

### New Capabilities
- `reliable-selected-option-trigger`: Selected input option styling uses stable trigger values that reliably activate in WPF.

### Modified Capabilities
- None.

## Impact

- Affects mechanic input row view models, WPF button bindings/styles, and focused App tests.
- No core input or output behavior changes.
