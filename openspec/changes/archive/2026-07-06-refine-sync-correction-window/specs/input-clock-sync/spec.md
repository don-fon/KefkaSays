## MODIFIED Requirements

### Requirement: Later inputs can schedule bounded clock correction

Later accepted inputs SHALL schedule smooth bounded correction when the observed logical time falls outside that input's configured on-time window.

#### Scenario: Mechanic-start input is accepted before resolve

- **GIVEN** an input opens at the same time as its mechanic starts
- **AND** the input is not the first accepted input
- **WHEN** the input is submitted before the mechanic resolve time
- **THEN** no clock correction is scheduled

#### Scenario: Mechanic-start input is accepted after resolve

- **GIVEN** an input opens at the same time as its mechanic starts
- **AND** the input is not the first accepted input
- **WHEN** the input is submitted after the mechanic resolve time
- **THEN** negative clock correction is scheduled, subject to correction clamps

#### Scenario: Post-start input keeps delay window

- **GIVEN** an input opens after its mechanic starts
- **AND** the input is not the first accepted input
- **WHEN** the input is submitted before `enableAt + maxInputDelaySeconds`
- **THEN** no clock correction is scheduled
