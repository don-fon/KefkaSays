## Design

`gameText.splitLines` controls the source value for `{text}`:

- `false`: `{text}` is the full formatted output text and operations run once.
- `true`: the output text is split on `\r\n`/`\n`, empty lines are ignored, and operations run once for each line with `{text}` set to that line.

Splitting happens after output rules generate display text and before operation execution. This keeps `key`, `text`, and `delay` semantics unchanged.
