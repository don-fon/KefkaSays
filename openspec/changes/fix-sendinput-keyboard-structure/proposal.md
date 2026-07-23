## Why

Published logs show game text output triggers, but `SendInput` returns zero before any text can be sent. The keyboard input structure passed to Win32 does not model the native `INPUT` union size, so Windows rejects the call.

## What Changes

- Use a native-compatible `INPUT` layout with the full Win32 input union.
- Include Win32 last-error details when `SendInput` fails.
- Add a focused structure test for the expected x64 layout size.

## Impact

- Affects Windows keyboard simulation used by game text output.
