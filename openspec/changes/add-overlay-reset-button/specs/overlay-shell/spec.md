## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Manual reset from overlay shell
- **WHEN** the user clicks the overlay reset button
- **THEN** the app resets the current input state, fight clock, timeline synchronization state, and output lifecycle state
- **AND** the overlay shell remains open
- **AND** the existing 2x2 region layout remains unchanged
