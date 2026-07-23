## MODIFIED Requirements

### Requirement: Output trigger channels
The system SHALL trigger configured output channels when an output lifecycle item becomes triggered.

#### Scenario: Triggered output can send text to game
- **WHEN** `gameText.enabled` is true
- **AND** an output display item becomes triggered
- **AND** the output id is not excluded by `gameText.excludedOutputIds`
- **THEN** the app executes the configured `gameText.operations` in order
- **AND** each text operation replaces `{text}` with the generated output text

#### Scenario: Disabled game text sends nothing
- **WHEN** `gameText.enabled` is false
- **AND** an output display item becomes triggered
- **THEN** no game text operations are executed
