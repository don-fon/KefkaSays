## ADDED Requirements

### Requirement: Final output display lifecycle
The system SHALL display outputs from `display.outputShowBeforeSeconds` before target time until `display.outputKeepAfterSeconds` after target time.

#### Scenario: Output progress shrinks to zero
- **WHEN** an output becomes visible before its target time
- **THEN** its progress bar starts full and continuously shrinks to empty at the target time

#### Scenario: Output triggers once
- **WHEN** logical time reaches an output target
- **THEN** the output trigger effect and log event happen once for that output
