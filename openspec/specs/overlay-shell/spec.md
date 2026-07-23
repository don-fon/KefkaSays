# overlay-shell Specification

## Purpose
This specification captures the current overlay-shell behavior for KefkaSays.

## Requirements

### Requirement: Four floating overlay windows
The system SHALL provide four independent WPF floating windows for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Regions are placed by role
- **WHEN** the application starts with the default configuration
- **THEN** Exdeath is placed top-left, Chaos top-right, Kefka bottom-left, and output bottom-right

#### Scenario: Window chrome stays game-friendly
- **WHEN** any overlay window is shown
- **THEN** it is borderless, always on top, hidden from the taskbar, and does not steal game focus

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

### Requirement: Mouse interaction respects overlay purpose
The output region SHALL be non-interactive, and mechanic regions SHALL accept mouse input only on option buttons during normal play.

#### Scenario: Output region does not submit input
- **WHEN** the player clicks output text or output progress
- **THEN** the output region does not submit mechanic input

#### Scenario: Mechanic option button can submit input
- **WHEN** the player clicks the active left or right option button
- **THEN** the application submits the corresponding `InputSide` through the shared input coordinator

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Closing overlay uses normal shutdown cleanup
- **WHEN** the user closes the overlay shell
- **THEN** the application requests WPF shutdown
- **AND** exit cleanup disposes input, timer, TTS, game text, and session log resources
- **AND** startup is not blocked by a named single-instance guard

### Requirement: Clean App Process Lifecycle
The app SHALL not leave lingering same-path `KefkaSays.App` processes after the overlay has been closed.

#### Scenario: Closing completes process termination
- **WHEN** shutdown cleanup has written the final session state
- **THEN** the app terminates the current process

#### Scenario: Startup removes stale same-path instances
- **WHEN** a new app instance starts
- **AND** older `KefkaSays.App` processes are running from the same executable path
- **THEN** the new instance terminates those older same-path processes
- **AND** startup continues without using a single-instance mutex

### Requirement: Keyboard Hook Dispatch Boundary
The global keyboard hook SHALL keep callbacks lightweight and SHALL NOT run input submission, logging, or UI mutation inline from the hook callback.

#### Scenario: Hotkey is received by the hook
- **WHEN** the hook recognizes a configured hotkey
- **THEN** it dispatches the input side to normal application execution
- **AND** the business submission and session logging happen outside the hook callback
