## ADDED Requirements

### Requirement: Output rules support input combinations

The system SHALL support `comboMap` output rules that map ordered combinations of accepted input values to one output line.

#### Scenario: Two true/false inputs produce four outputs

- **GIVEN** a `comboMap` references two inputs
- **AND** both inputs have been accepted
- **WHEN** output rules are evaluated
- **THEN** the accepted values are joined in configured order
- **AND** the matching map text is returned

#### Scenario: Combination input is missing

- **GIVEN** a `comboMap` references multiple inputs
- **AND** one referenced input is missing
- **WHEN** output rules are evaluated
- **THEN** a missing-input prompt is returned for the first missing input

#### Scenario: Combination map is incomplete

- **GIVEN** a `comboMap` does not include every combination of referenced input option values
- **WHEN** timeline config validation runs
- **THEN** validation fails
