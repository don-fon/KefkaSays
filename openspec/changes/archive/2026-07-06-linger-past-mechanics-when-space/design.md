## Context

Mechanic display already trims visible cards to `display.maxCardsPerRegion`. That means additional past cards can be considered as low-priority candidates without exceeding the visible card count.

## Approach

- Interpret `mechanicKeepAfterSeconds` as the guaranteed retention window.
- Interpret `mechanicIdleKeepAfterSeconds` as extra low-priority retention.
- Extend candidate visibility by both values, then let existing priority and max-card trimming remove past cards when current/upcoming mechanics need the slots.
- Include the extra idle retention in timeline-complete input-clock-sync timing.

## Risks

- Past cards may remain visible longer than expected if no other mechanics are competing. This is intentional and bounded by the new setting.
