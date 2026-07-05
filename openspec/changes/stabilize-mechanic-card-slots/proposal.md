## Why

Mechanic cards are rendered as a variable-length list. When a region goes from two visible mechanics to one, the remaining lower card is reflowed into the top position, which looks like a sudden jump.

## What Changes

- Keep a fixed number of mechanic card slots per region based on `display.maxCardsPerRegion`.
- Preserve a visible card's existing slot while it remains visible.
- Render empty slots as invisible placeholders that still reserve layout space.
- Add focused App tests for stable slot behavior.

## Capabilities

### New Capabilities
- `stable-mechanic-card-slots`: Mechanic regions reserve fixed card slots and avoid moving surviving cards when other cards enter or leave.

### Modified Capabilities
- None.

## Impact

- Affects mechanic region view models, WPF card visibility binding, and focused App tests.
- No core timeline visibility or ordering changes.
