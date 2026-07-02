## ADDED Requirements

### Requirement: Four floating overlay windows
The system SHALL provide four independent WPF floating windows for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Regions are placed by role
- **WHEN** the application starts with the default configuration
- **THEN** Exdeath is placed top-left, Chaos top-right, Kefka bottom-left, and output bottom-right

#### Scenario: Window chrome stays game-friendly
- **WHEN** any overlay window is shown
- **THEN** it is borderless, always on top, hidden from the taskbar, and does not steal game focus

### Requirement: Mechanic region display
The system SHALL show current mechanic, continuous progress, next upcoming mechanic, input options, recorded result, and active input row for each boss region.

#### Scenario: Inactive input rows are not selectable
- **WHEN** an input row is not the current active input
- **THEN** the row is visually dimmed and cannot submit input

#### Scenario: Input rows use option text
- **WHEN** an input row is rendered
- **THEN** its description is generated from left and right option text without a separate label

### Requirement: Output region displays only conclusions
The output window SHALL show only final player action conclusions and continuous progress.

#### Scenario: Output hides source details
- **WHEN** an output is displayed
- **THEN** the output area omits boss name, mechanic source, skill name, condition trace, raw input history, and exact decimal countdown

### Requirement: Mouse interaction respects overlay purpose
The output window SHALL be fully mouse-transparent, and mechanic windows SHALL accept mouse input only on option buttons during normal play.

#### Scenario: Output window does not block game input
- **WHEN** the player clicks through the output window
- **THEN** the output window does not receive the mouse action

#### Scenario: Mechanic option button can submit input
- **WHEN** the player clicks the active left or right option button
- **THEN** the application submits the corresponding `InputSide` through the shared input coordinator
