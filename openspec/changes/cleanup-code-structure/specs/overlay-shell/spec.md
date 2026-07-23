## ADDED Requirements

### Requirement: Keyboard Hook Dispatch Boundary
The global keyboard hook SHALL keep callbacks lightweight and SHALL NOT run input submission, logging, or UI mutation inline from the hook callback.

#### Scenario: Hotkey is received by the hook
- **WHEN** the hook recognizes a configured hotkey
- **THEN** it dispatches the input side to normal application execution
- **AND** the business submission and session logging happen outside the hook callback
