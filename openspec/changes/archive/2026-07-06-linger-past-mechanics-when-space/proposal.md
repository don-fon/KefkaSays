## Why

Past mechanics currently disappear as soon as their normal keep-after window ends. When a region has spare card slots, that can make the display feel abrupt and lose useful context.

## What Changes

- Add `display.mechanicIdleKeepAfterSeconds`.
- Allow past mechanic cards to remain visible for that extra duration when the region still fits within `display.maxCardsPerRegion`.
- Keep active/current/upcoming mechanics prioritized when the region is crowded.

## Impact

- Affects timeline config, mechanic display selection, input-clock-sync timing, and focused tests.
