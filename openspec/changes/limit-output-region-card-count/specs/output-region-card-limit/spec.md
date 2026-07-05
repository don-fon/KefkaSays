## ADDED Requirements

### Requirement: Output region limits visible cards

The output region SHALL display no more than `display.maxCardsPerRegion` output cards at one time.

#### Scenario: More outputs overlap than the region can fit

- **GIVEN** three output events are visible at the same logical time
- **AND** `display.maxCardsPerRegion` is `2`
- **WHEN** output display state is requested
- **THEN** only two output cards are returned
- **AND** current output cards are preferred over upcoming output cards
- **AND** upcoming output cards are preferred over past output cards
