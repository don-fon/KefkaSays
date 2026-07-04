## ADDED Requirements

### Requirement: Mechanic regions hide internal input result text
Mechanic regions SHALL NOT display internal input ids or raw recorded values after an input is submitted.

#### Scenario: Accepted mouse input does not show debug result
- **WHEN** a player clicks a mechanic input option
- **THEN** the mechanic region records the input without displaying text like `exdeath2-truth: false`

#### Scenario: Input state remains available to rules
- **WHEN** a player submits a mechanic input
- **THEN** the accepted input remains stored by id for output rules and logging
