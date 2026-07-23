## MODIFIED Requirements

### Requirement: Input clock synchronization
The system SHALL use accepted input timing to correct the fight clock when synchronization is enabled.

#### Scenario: Late input applies full correction
- **WHEN** an accepted input arrives after its configured sync window
- **THEN** the system applies the full calculated correction immediately

#### Scenario: Negative correction does not move displayed time backward
- **WHEN** the full correction is negative
- **THEN** the displayed logical time does not move backward
- **AND** the clock resumes advancing once real time catches up
