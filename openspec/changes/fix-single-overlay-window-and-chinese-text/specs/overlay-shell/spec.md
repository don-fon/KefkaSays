## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Regions are placed inside one shell
- **WHEN** the application starts with the default configuration
- **THEN** exactly one combat overlay shell is shown, with Exdeath top-left, Chaos top-right, Kefka bottom-left, and output bottom-right inside that shell

#### Scenario: Regions form one connected panel
- **WHEN** the overlay shell lays out its four regions
- **THEN** the regions share edges in a contiguous 2x2 grid without gaps between region panels

#### Scenario: Window chrome stays game-friendly
- **WHEN** the overlay shell is shown
- **THEN** it is borderless, always on top, hidden from the taskbar, DPI aware, and does not steal game focus

### Requirement: Mechanic region display
The system SHALL show current mechanic, continuous progress, next upcoming mechanic, input options, recorded result, and active input row for each boss region.

#### Scenario: Inactive input rows are not selectable
- **WHEN** an input row is not the current active input
- **THEN** the row is visually dimmed and cannot submit input

#### Scenario: Input rows use option text
- **WHEN** an input row is rendered
- **THEN** its description is generated from left and right option text without a separate label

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
