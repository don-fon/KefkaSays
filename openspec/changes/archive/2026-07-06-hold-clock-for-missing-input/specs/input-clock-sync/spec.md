## ADDED Requirements

### Requirement: Missing current input delays the running clock

When the current required input is overdue, the system SHALL delay logical time until that input is submitted.

#### Scenario: Current mechanic-start input is missing after resolve

- **GIVEN** the clock is running
- **AND** the current input opened at mechanic start
- **AND** the current input remains unanswered after mechanic resolve
- **WHEN** the refresh loop evaluates missing input delay
- **THEN** logical time stops advancing

#### Scenario: Held clock resumes after input

- **GIVEN** logical time is held because the current input is overdue
- **WHEN** that input is submitted
- **THEN** the clock resumes from the held logical time
