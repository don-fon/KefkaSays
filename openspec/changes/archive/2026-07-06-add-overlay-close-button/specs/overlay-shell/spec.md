## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Overlay can be closed from the shell
- **WHEN** the overlay shell is visible
- **THEN** a compact close button is available on the overlay
- **AND** activating it shuts down the application through the normal application exit path

#### Scenario: Close button does not change combat region layout
- **WHEN** the close button is rendered
- **THEN** the Exdeath, Chaos, Kefka, and output regions remain in the existing contiguous 2x2 grid
