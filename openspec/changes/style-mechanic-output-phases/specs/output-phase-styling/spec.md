## ADDED Requirements

### Requirement: Output entries expose target phase
Output entries SHALL expose whether they are upcoming, current, or past based on logical time relative to their target time.

#### Scenario: Upcoming output entry
- **WHEN** logical time is before an output target time
- **THEN** the output phase is `Upcoming`

#### Scenario: Current output entry
- **WHEN** logical time is at or after the output target time and within the current emphasis window
- **THEN** the output phase is `Current`

#### Scenario: Past output entry
- **WHEN** logical time is after the current emphasis window but still inside the output retention window
- **THEN** the output phase is `Past`

### Requirement: Current output is visually dominant
The output region SHALL render current output entries with stronger emphasis than upcoming or past entries.

#### Scenario: Multiple phases visible together
- **WHEN** upcoming, current, and past output entries are visible together
- **THEN** each entry exposes a distinct phase style and the current entry is visually strongest
