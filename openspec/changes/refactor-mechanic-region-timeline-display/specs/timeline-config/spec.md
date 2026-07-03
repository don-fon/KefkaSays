## ADDED Requirements

### Requirement: Mechanic display windows are derived from timeline config
The system SHALL use `display.mechanicShowBeforeSeconds`, `display.mechanicKeepAfterSeconds`, and `display.maxCardsPerRegion` to choose visible mechanic cards per boss region.

#### Scenario: Future mechanic enters visible card list
- **WHEN** logical time reaches `mechanic start - mechanicShowBeforeSeconds`
- **THEN** that mechanic can appear in its region's card list

#### Scenario: Resolved mechanic remains briefly visible
- **WHEN** logical time is after a mechanic's resolve or instant time but before the keep-after window ends
- **THEN** that mechanic can remain visible as a resolved card
