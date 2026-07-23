## Why

Holding the logical clock when an expected input is overdue makes the overlay fall behind the real fight. Users still need the missing option to remain visible, but time and upcoming mechanics should continue advancing.

## What Changes

- Stop freezing/releasing the fight clock based on overdue current input.
- Keep existing display behavior that retains cards with pending enabled inputs.
- Preserve early-input idle auto reset behavior.

## Impact

- Affects app timer loop and input coordination tests.
- Existing sync correction still applies when late inputs are eventually submitted.
