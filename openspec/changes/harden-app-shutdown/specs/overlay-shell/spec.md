## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Only one overlay process runs
- **WHEN** a second app process starts while another instance is already running
- **THEN** the second process requests shutdown before showing an overlay shell

#### Scenario: Closing overlay exits process after cleanup
- **WHEN** the app exits
- **THEN** it disposes input, timer, TTS, and session log resources
- **AND** it releases the single-instance guard
- **AND** it requests process termination after cleanup
