## ADDED Requirements

### Requirement: Past mechanics linger when card slots are available

Mechanic regions SHALL allow past mechanic cards to remain visible beyond the normal keep-after window when doing so does not exceed `display.maxCardsPerRegion`.

#### Scenario: Spare slot allows extra past card

- **GIVEN** a past mechanic has exceeded `display.mechanicKeepAfterSeconds`
- **AND** it is still within `display.mechanicIdleKeepAfterSeconds`
- **AND** the region has fewer visible candidates than `display.maxCardsPerRegion`
- **WHEN** visible mechanic cards are requested
- **THEN** the past mechanic card remains visible

#### Scenario: Crowded region drops extra past card

- **GIVEN** a past mechanic is only visible because of idle keep-after
- **AND** current or upcoming mechanics fill `display.maxCardsPerRegion`
- **WHEN** visible mechanic cards are requested
- **THEN** the extra past mechanic card is not returned
