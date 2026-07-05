## MODIFIED Requirements

### Requirement: Early-input idle reset uses real elapsed time

The system SHALL reset possible accidental starts when only one or two inputs have been accepted and no additional input is accepted for 30 seconds of real elapsed time.

#### Scenario: Logical time is held by a missing input

- **GIVEN** the clock is running
- **AND** one input has been accepted
- **AND** logical time is held because the next input is overdue
- **WHEN** 30 seconds of monotonic time pass without another accepted input
- **THEN** the system requests an early-input idle reset
