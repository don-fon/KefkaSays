## ADDED Requirements

### Requirement: Timeline completion resets the session
The overlay SHALL reset to the armed initial state after all configured timeline mechanics and outputs have ended.

#### Scenario: Timeline reaches end
- **WHEN** logical time is after the latest configured mechanic/output end plus its retention window
- **THEN** input-clock-sync policy requests a reset

### Requirement: Early accidental input inactivity resets the session
The overlay SHALL reset after accidental early input inactivity.

#### Scenario: One early input idles too long
- **WHEN** the clock is running
- **AND** exactly one accepted input exists
- **AND** logical time is more than 30 seconds after the latest accepted input
- **THEN** input-clock-sync policy requests a reset

#### Scenario: Two early inputs idle too long
- **WHEN** the clock is running
- **AND** exactly two accepted inputs exist
- **AND** logical time is more than 30 seconds after the latest accepted input
- **THEN** input-clock-sync policy requests a reset

#### Scenario: More than two inputs do not use accidental reset
- **WHEN** three or more accepted inputs exist
- **THEN** accidental input inactivity does not request reset

### Requirement: Reset clears output lifecycle
Auto reset SHALL clear input state, clock state, sync state, and output lifecycle trigger state.

#### Scenario: Auto reset applied
- **WHEN** an auto reset is applied
- **THEN** the clock returns to the configured initial armed time
- **AND** accepted inputs are cleared
- **AND** output trigger state is cleared
