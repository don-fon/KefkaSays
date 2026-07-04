## ADDED Requirements

### Requirement: Selected input option uses distinct style
Completed mechanic input rows SHALL visually distinguish the selected option from the unselected option.

#### Scenario: Left option selected
- **WHEN** an input row is completed with the left option
- **THEN** the left option exposes selected state and the right option does not

#### Scenario: Right option selected
- **WHEN** an input row is completed with the right option
- **THEN** the right option exposes selected state and the left option does not

#### Scenario: Active input is separate from selected input
- **WHEN** an input row is currently active and not yet completed
- **THEN** it exposes active highlight state without exposing selected option state
