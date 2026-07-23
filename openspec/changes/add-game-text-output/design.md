## Design

Configuration:

```jsonc
"gameText": {
  "enabled": false,
  "operations": [
    { "type": "key", "key": "Enter" },
    { "type": "text", "text": "/s {text}" },
    { "type": "key", "key": "Enter" }
  ],
  "excludedOutputIds": []
}
```

Supported operation types:

- `key`: sends a named key such as `Enter`.
- `text`: sends text after replacing `{text}` with the output text.
- `delay`: waits `delayMs` milliseconds.

The app builds the same output text used by TTS and sends it to both TTS and game text services when an output is triggered. Game text has its own enable switch and exclusion list.

The concrete Windows sender uses `SendInput` with virtual keys for key operations and Unicode keyboard input for text operations. Tests use a recording sender.
