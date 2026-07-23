## MODIFIED Requirements

### Requirement: Game Text Paste Sending
The system SHALL send configured text operations by pasting the resolved text into the active foreground target.

#### Scenario: Text operation sends stable paste command
- **WHEN** a game text operation of type `text` is executed
- **THEN** the resolved text is placed on the clipboard with retry for temporary clipboard contention
- **AND** a keyboard paste command is sent with human-like delays between key transitions
- **AND** the resolved text remains available on the clipboard after the paste command
