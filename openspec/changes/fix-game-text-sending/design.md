## Design

`OutputGameTextService` will accept an optional async logger. It logs only triggered outputs and per-message outcomes, avoiding noisy timer ticks when no output fired.

`WindowsKeyboardGameTextSender.SendTextAsync` will put text on the clipboard and send `Ctrl+V`. Config stays unchanged: existing `{ "type": "text", "text": "/s {text}" }` operations still mean "send this text".

The clipboard contents are restored shortly after the paste input is sent. If clipboard access fails, the exception is allowed to surface to the service logger.
