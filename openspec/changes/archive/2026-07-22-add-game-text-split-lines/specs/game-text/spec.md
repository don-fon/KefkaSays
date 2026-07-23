## MODIFIED Requirements

### Requirement: Game Text Output Channel
The system SHALL trigger configured game text operations when an output lifecycle item becomes triggered.

#### Scenario: Game text can split multiline output
- **WHEN** `gameText.enabled` is true
- **AND** `gameText.splitLines` is true
- **AND** a triggered output generates multiple non-empty text lines
- **THEN** the app executes the configured `gameText.operations` once per line
- **AND** each text operation replaces `{text}` with the current line

#### Scenario: Game text can keep multiline output as one message
- **WHEN** `gameText.enabled` is true
- **AND** `gameText.splitLines` is false
- **THEN** the app executes the configured `gameText.operations` once using the full generated output text
