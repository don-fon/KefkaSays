## Design

Keyboard submissions continue to use the current-input path.

Mouse submissions from mechanic rows include the row `inputId`. If the row is already completed, the coordinator replaces that stored value with the newly clicked side. This edit is accepted only for mouse input, and it does not start the clock, fast-forward, schedule sync correction, or release a held clock.

For active rows, the same mouse method delegates to the normal current-input path so first input and sync behavior stay intact.

The UI marks completed rows as clickable while preserving their selected styling.
