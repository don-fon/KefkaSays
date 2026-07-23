## MODIFIED Requirements

### Requirement: Mechanic region display
The system SHALL show visible mechanic cards for each boss region, including current/previous and next mechanics when they are within the configured display window.

#### Scenario: Region can show multiple mechanics
- **WHEN** a previous/current mechanic remains visible and a later mechanic is also within the show-before window
- **THEN** the region displays both mechanic cards up to `display.maxCardsPerRegion`

#### Scenario: Mechanic cards show progress
- **WHEN** a cast mechanic is visible and the logical timeline advances between its start and resolve time
- **THEN** the card's continuous progress bar advances from empty toward full

#### Scenario: Inactive input rows are not selectable
- **WHEN** an input row is not the current active input
- **THEN** the row is visually dimmed and cannot submit input

#### Scenario: Input option text is on buttons
- **WHEN** an input row is rendered
- **THEN** the left and right buttons display the configured option text, such as `真` and `假`, rather than showing generic `Left` or `Right` or hotkey names

#### Scenario: Option buttons receive mouse clicks
- **WHEN** the user clicks an active option button in a mechanic card
- **THEN** the click submits that option through the shared input submission path
- **AND** the overlay drag behavior does not consume the button click
- **AND** timer refreshes do not rebuild the active button during the click lifecycle

### Requirement: Output region displays only conclusions
The output region SHALL show only final player action conclusions and continuous progress.

#### Scenario: Output hides source details
- **WHEN** an output is displayed
- **THEN** the output area omits boss name, mechanic source, skill name, condition trace, raw input history, and exact decimal countdown
