## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Closing overlay shuts down speech resources
- **WHEN** the user closes the overlay shell
- **THEN** the application shuts down
- **AND** pending output TTS repeat work is cancelled
- **AND** SAPI speech resources are stopped and released
