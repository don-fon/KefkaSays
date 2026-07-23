## Why

Logs show game text can trigger and key presses such as Enter work, but pasted text can still fail in game. Manual Ctrl+V works, which points to paste timing and clipboard availability rather than output evaluation or hotkey permissions.

## What Changes

- Retry clipboard writes when the clipboard is temporarily busy.
- Leave generated text on the clipboard instead of restoring it immediately.
- Send paste key events with small delays between key down/up transitions.

## Impact

- Affects game text `text` operations only.
- Clipboard contents will remain as the generated game text after a text operation.
