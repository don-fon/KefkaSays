## Context

`TimelineDisplayService` currently creates all visible mechanic cards, sorts by distance from the current logical time, and then takes `display.maxCardsPerRegion`. This can drop an older resolved mechanic even when it owns the current active input.

## Approach

- Use `MechanicCardState.IsActive` as the display selection priority.
- Select active cards before non-active cards, then keep the existing distance/time tie-breakers.
- Sort the selected cards by display time before returning, preserving the current visual ordering model.

## Risks

- A newer mechanic can be hidden while an older card waits for required input. This is intentional because missing required input blocks timeline outputs.
