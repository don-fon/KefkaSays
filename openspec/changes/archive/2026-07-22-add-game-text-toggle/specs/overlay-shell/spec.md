## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Game text output can be toggled from overlay
- **WHEN** the overlay shell is shown
- **THEN** it displays a compact game text toggle initialized from `gameText.enabled`
- **WHEN** the user changes the toggle
- **THEN** game text output is enabled or disabled for future triggered outputs
- **AND** the timeline config file is not modified
