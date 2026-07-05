## ADDED Requirements

### Requirement: Active mechanic cards are retained

Mechanic regions SHALL retain the mechanic card containing the current active input before applying the per-region card limit.

#### Scenario: A post-resolve input is still unanswered

- **GIVEN** a resolved mechanic has an enabled unanswered input
- **AND** that input is the current active input
- **AND** more mechanics are visible than `display.maxCardsPerRegion`
- **WHEN** visible mechanic cards are requested
- **THEN** the resolved mechanic card remains visible
- **AND** the active input row remains highlighted
