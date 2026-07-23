# input-coordination Specification

## Purpose
This specification captures the current input-coordination behavior for KefkaSays.

## Requirements

### Requirement: Ordered timeline input
The system SHALL accept timeline inputs in configured order for keyboard hotkeys and normal current-input submissions.

#### Scenario: Late missing input does not freeze progress
- **WHEN** the timeline has advanced past a missing input's expected timing window
- **AND** the user submits that input late
- **THEN** the input is recorded
- **AND** no negative time correction is scheduled
- **AND** the logical clock continues advancing without waiting to absorb a backward correction
