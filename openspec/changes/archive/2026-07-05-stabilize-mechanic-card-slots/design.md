## Context

The core display service returns the currently visible mechanic cards. The WPF view model mirrors that list directly, so the `ItemsControl` reflows when the list shrinks.

## Goals / Non-Goals

**Goals:**
- Keep a surviving mechanic card in the same visual slot when another card disappears.
- Reserve two card-height slots in each region by default.
- Preserve existing card state, input commands, and button identity when possible.

**Non-Goals:**
- No animation system.
- No changes to core card selection rules.
- No scrollable mechanic region.

## Decisions

- Keep `MechanicRegionViewModel.Cards` at a fixed size equal to `display.maxCardsPerRegion`.
- Add placeholder support to `MechanicCardViewModel`; placeholder cards are hidden but reserve space.
- On refresh, first retain visible cards in their existing slot by `MechanicId`, then fill empty slots with new visible cards in display order.
- Bind card `Visibility` to hidden rather than collapsed so empty slots keep their height.

## Risks / Trade-offs

- Invisible placeholders reserve space even with no visible cards; mitigation: this is intentional to stabilize layout within the fixed overlay quadrant.
