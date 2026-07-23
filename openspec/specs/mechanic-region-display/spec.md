# mechanic-region-display Specification

## Purpose
This specification captures mechanic region card display, layout, phase styling, retention, and mechanic buff icon behavior for KefkaSays.

## Requirements

### Requirement: Active mechanic cards are retained

Mechanic regions SHALL retain the mechanic card containing the current active input before applying the per-region card limit.

#### Scenario: A post-resolve input is still unanswered

- **GIVEN** a resolved mechanic has an enabled unanswered input
- **AND** that input is the current active input
- **AND** more mechanics are visible than `display.maxCardsPerRegion`
- **WHEN** visible mechanic cards are requested
- **THEN** the resolved mechanic card remains visible
- **AND** the active input row remains highlighted

### Requirement: Timeline declares reusable buff icons
The timeline config SHALL support a top-level `buffIcons` map from buff id to relative icon path.

#### Scenario: Buff icon path is configured
- **WHEN** the timeline declares `buffIcons.acceleration-bomb`
- **THEN** the config exposes the configured relative icon path for that id

### Requirement: Mechanics reference buff icons
Mechanics SHALL support a `buffs` list of buff icon ids.

#### Scenario: Mechanic display state includes buff icons
- **WHEN** a visible mechanic references configured buff ids
- **THEN** the mechanic card state includes those buff icon ids and paths in timeline order

### Requirement: Buff icon references are validated
Timeline validation SHALL reject invalid buff icon configuration.

#### Scenario: Mechanic references unknown buff icon
- **WHEN** a mechanic `buffs` entry does not exist in `buffIcons`
- **THEN** validation fails with an unknown buff icon error

#### Scenario: Buff icon path is absolute
- **WHEN** a `buffIcons` entry uses a rooted or absolute path
- **THEN** validation fails with a relative path error

### Requirement: Mechanic card renders buff icons
The overlay SHALL render a mechanic's configured buff icons next to the mechanic title.

#### Scenario: Phase and input state remain independent
- **WHEN** a mechanic card has buff icons
- **THEN** existing mechanic phase and input state remain available unchanged

### Requirement: Mechanic cards expose timeline phase
Mechanic cards SHALL expose whether they are upcoming, current, or past based on logical time relative to mechanic start and resolve time.

#### Scenario: Upcoming mechanic card
- **WHEN** logical time is before a visible mechanic's start time
- **THEN** the mechanic card phase is `Upcoming`

#### Scenario: Current mechanic card
- **WHEN** logical time is at or after mechanic start and before mechanic resolve
- **THEN** the mechanic card phase is `Current`

#### Scenario: Past mechanic card
- **WHEN** logical time is at or after mechanic resolve and the mechanic has no enabled incomplete inputs
- **THEN** the mechanic card phase is `Past`

#### Scenario: Resolved mechanic with pending enabled input remains current
- **WHEN** logical time is at or after mechanic resolve and the mechanic has an enabled incomplete input
- **THEN** the mechanic card phase is `Current`

#### Scenario: Late completed input controls post-resolve retention
- **WHEN** a mechanic input is completed after the mechanic resolve time
- **THEN** the mechanic card remains visible until the configured keep-after duration has elapsed after that input completion

### Requirement: Mechanic card phases have distinct styles
The overlay SHALL render upcoming, current, and past mechanic cards with distinct visual styles.

#### Scenario: Phase style state reaches WPF
- **WHEN** a mechanic card view model is refreshed
- **THEN** it exposes a stable phase style value for WPF triggers

### Requirement: Mechanic regions hide internal input result text
Mechanic regions SHALL NOT display internal input ids or raw recorded values after an input is submitted.

#### Scenario: Accepted mouse input does not show debug result
- **WHEN** a player clicks a mechanic input option
- **THEN** the mechanic region records the input without displaying text like `exdeath2-truth: false`

#### Scenario: Input state remains available to rules
- **WHEN** a player submits a mechanic input
- **THEN** the accepted input remains stored by id for output rules and logging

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

### Requirement: Mechanic regions preserve card slots
Mechanic regions SHALL reserve a fixed number of card slots and keep surviving visible cards in their existing slot when other cards disappear.

#### Scenario: Surviving lower card remains in lower slot
- **WHEN** two mechanic cards are visible and the upper card leaves the visible window while the lower card remains visible
- **THEN** the remaining card stays in its previous lower slot

#### Scenario: Empty slots reserve layout space
- **WHEN** a mechanic card slot has no visible card
- **THEN** the slot remains in the layout as an invisible placeholder

#### Scenario: Newly visible cards fill available slots
- **WHEN** a new mechanic card becomes visible and an empty slot is available
- **THEN** the new card is assigned to an empty slot without moving already visible cards

### Requirement: Default quadrants fit two mechanic cards
The default overlay shell layout SHALL allocate enough vertical space for each mechanic quadrant to show two mechanic cards without clipping normal card content.

#### Scenario: Shell opens with taller default height
- **WHEN** the overlay shell XAML is loaded
- **THEN** its default height is at least 560 pixels

#### Scenario: Mechanic card chrome is compact
- **WHEN** mechanic cards render inside a region
- **THEN** title, card, progress, and button spacing use compact dimensions suitable for two visible cards

#### Scenario: Two-by-two layout remains contiguous
- **WHEN** the overlay shell XAML is loaded
- **THEN** it still uses two rows and two columns with no gaps between the four regions
