## ADDED Requirements

### Requirement: Game Text Diagnostics
The system SHALL record diagnostic session log events when triggered game text output is processed.

#### Scenario: Triggered text output is logged
- **WHEN** an output triggers game text sending
- **THEN** the session log records the output id and generated text
- **AND** the session log records whether each message was sent or failed

### Requirement: Game Text Paste Sending
The system SHALL send configured text operations by pasting the resolved text into the active foreground target.

#### Scenario: Text operation sends paste command
- **WHEN** a game text operation of type `text` is executed
- **THEN** the resolved text is placed on the clipboard
- **AND** a keyboard paste command is sent to the foreground target
