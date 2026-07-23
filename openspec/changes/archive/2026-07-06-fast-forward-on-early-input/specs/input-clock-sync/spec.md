## ADDED Requirements

### Requirement: Early accepted inputs fast-forward logical time

When an accepted input is submitted before its sync anchor, the system SHALL immediately advance logical time to that anchor.

#### Scenario: Later input is submitted before cast start

- **GIVEN** the clock is running
- **AND** the current input is available before its `enableAt`
- **WHEN** the input is accepted before `enableAt`
- **THEN** logical time advances to `enableAt`
- **AND** the fast-forward is not applied as a slow smooth correction

#### Scenario: First input is submitted before its anchor

- **GIVEN** the clock is armed
- **AND** the first current input is available before its `enableAt`
- **WHEN** the input is accepted
- **THEN** the clock starts and logical time advances to `enableAt`
