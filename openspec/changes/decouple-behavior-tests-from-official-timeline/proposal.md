## Why

Several behavior tests depend on `Config/timeline.jsonc`, which is edited frequently while authoring the timeline. This makes feature tests fail when timeline content changes even if the underlying behavior is still correct.

## What Changes

- Add focused test timeline factories for behavior tests.
- Move timeline display and output behavior tests away from the official timeline file.
- Keep official timeline tests limited to loading, validation, and intentional content checks.

## Capabilities

### Modified Capabilities
- `test-isolation`: Behavior tests use minimal in-memory timeline configs instead of mutable production timeline content.

## Impact

- Affects test code only.
- No runtime behavior changes.
