## Why

`version` and `name` do not affect runtime behavior and add unnecessary noise to timeline authoring.

## What Changes

- Remove top-level `version` and `name` from timeline config.
- Remove the corresponding model fields and validator requirements.
- Update tests to validate behavior without relying on those metadata fields.

## Impact

- Affects timeline config schema, official timeline config, and config-related tests.
