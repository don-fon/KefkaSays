## Why

Some mechanics have inputs that become available after the cast resolves, such as Grand Cross 1's short/long choice. If that input is not submitted, the card can be pushed out by later mechanics when a region has more visible candidates than card slots.

## What Changes

- Prioritize the mechanic card containing the current active input before applying `display.maxCardsPerRegion`.
- Keep existing chronological ordering after the visible set is selected.

## Impact

- Affects `TimelineDisplayService` card selection.
- Adds focused core coverage for active post-resolve input retention.
