## Why

Game text sending mirrors triggered overlay outputs into the game chat. When an output rule references a missing input, the overlay intentionally shows generated diagnostic prompts such as `缺少输入：...`, but those prompts should not be sent into the game.

## What Changes

- Filter generated diagnostic output lines before formatting game text and TTS messages.
- Keep overlay display behavior unchanged.
- Add focused coverage for filtering missing-input diagnostics from TXT sends.

## Impact

- Affected specs: game-text-output
- Affected code: `OutputGameTextService`, `OutputTtsService`, app tests
