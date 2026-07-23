# input-display Specification

## Purpose
This specification captures input option display, active-state, selected-state, and trigger reliability behavior for KefkaSays.

## Requirements

### Requirement: Active input options are highlighted
The overlay SHALL visually distinguish option buttons for the currently actionable input row from inactive input rows.

#### Scenario: Current input row is highlighted
- **WHEN** an input row is the current active input
- **THEN** both option buttons for that row expose active highlight state and remain executable

#### Scenario: Inactive input row is subdued
- **WHEN** an input row is not the current active input
- **THEN** its option buttons do not expose active highlight state and are not executable

### Requirement: Selected option style uses stable trigger value
The selected input option style SHALL be driven by a stable string state that WPF style triggers can compare reliably.

#### Scenario: Left selected option exposes selected trigger value
- **WHEN** an input row has the left option selected
- **THEN** the left option visual state is `Selected` and the right option visual state is empty

#### Scenario: Right selected option exposes selected trigger value
- **WHEN** an input row has the right option selected
- **THEN** the right option visual state is `Selected` and the left option visual state is empty

#### Scenario: Unselected active option has no selected trigger value
- **WHEN** an input row is active but not completed
- **THEN** neither option exposes the `Selected` visual state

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
