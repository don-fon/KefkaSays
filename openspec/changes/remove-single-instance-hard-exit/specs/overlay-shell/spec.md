## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Closing overlay uses normal shutdown cleanup
- **WHEN** the user closes the overlay shell
- **THEN** the application requests WPF shutdown
- **AND** exit cleanup disposes input, timer, TTS, game text, and session log resources
- **AND** startup is not blocked by a named single-instance guard
