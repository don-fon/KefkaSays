## Why

Some users want output callouts to be sent into the game chat at the same moment they are announced by TTS, so party members can see the same resolved instruction.

## What Changes

- Add a configurable `gameText` output channel.
- Trigger game text from the same output lifecycle events as TTS.
- Support configurable keyboard operation sequences using key, text, and delay actions.
- Keep the feature disabled by default.

## Impact

- Affects timeline config schema/validation.
- Adds a Windows keyboard simulation service in the WPF app.
- Adds app/core tests for config validation and output triggering.
