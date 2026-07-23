## Why

The app only supports starting the timeline after the first valid input. Keeping `clock.startMode` configurable adds noise without changing behavior.

## What Changes

- Remove `clock.startMode` from timeline config.
- Remove the corresponding config model field and validator check.
- Keep the existing fixed first-valid-input startup behavior.

## Impact

- Affects timeline config schema, official timeline config, and test factories.
