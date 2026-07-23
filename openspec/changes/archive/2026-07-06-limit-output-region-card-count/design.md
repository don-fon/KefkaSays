## Context

Mechanic regions already use `display.maxCardsPerRegion` to limit visible cards. The output region returns every visible output, which can exceed the available space.

## Approach

- Keep using `display.maxCardsPerRegion` as the shared per-region card limit.
- Build the full visible output set first so each output phase can be computed normally.
- Select at most the configured limit by priority:
  - current
  - upcoming
  - past
- Use distance to the output display time as a tie-breaker, then restore display-time ordering for the final list.

## Risks

- A past output can be hidden while a current and upcoming output are visible. This is intentional because the past output is less actionable.
