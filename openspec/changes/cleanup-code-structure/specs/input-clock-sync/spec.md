## ADDED Requirements

### Requirement: Simplified Input Timing
Input timing SHALL use immediate clock start and early-input fast-forward without retaining obsolete scheduled correction calculations.

#### Scenario: Early input is submitted before its anchor
- **WHEN** an enabled input is submitted before its configured anchor time
- **THEN** the clock fast-forwards to that anchor
- **AND** no scheduled correction is produced

#### Scenario: Late input is submitted
- **WHEN** an input is submitted after its configured timing window
- **THEN** the clock continues from the current logical time
- **AND** no negative correction or progress freeze is scheduled
