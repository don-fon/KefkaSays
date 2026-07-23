## Why

Some output text intentionally contains line breaks, especially compact combo instructions. Sending those as one chat message is hard to read and can exceed practical chat length.

## What Changes

- Add `gameText.splitLines`.
- When enabled, split generated output text by line breaks and execute the full game text operation sequence once per non-empty line.
- Keep the existing single-message behavior when disabled.

## Impact

- Affects game text config and output sending.
- Adds focused service/config tests.
