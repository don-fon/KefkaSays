## MODIFIED Requirements

### Requirement: Ordered timeline input
The system SHALL accept timeline inputs in configured order for keyboard hotkeys and normal current-input submissions.

#### Scenario: Missing input does not freeze time
- **WHEN** the timeline is running
- **AND** the current input remains missing past its expected timing window
- **THEN** the logical clock continues to advance
- **AND** the missing input remains available for later submission

#### Scenario: Missing input card remains visible while time advances
- **WHEN** a mechanic has an enabled input that has not been submitted
- **AND** the logical time has advanced beyond that mechanic's normal keep-after window
- **THEN** the mechanic card remains visible
- **AND** the missing input row remains active
