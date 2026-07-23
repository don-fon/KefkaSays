## Why

Output span titles can be redundant when the output has buff icons and output rule text. The UI already collapses empty titles, but config validation still rejects titleless span outputs.

## What Changes

- Allow span outputs to omit `title`.
- Continue requiring valid span timing and output content through rules and/or buffs.

## Impact

- Affects timeline config validation.
- Allows the official timeline to remove redundant span titles.
