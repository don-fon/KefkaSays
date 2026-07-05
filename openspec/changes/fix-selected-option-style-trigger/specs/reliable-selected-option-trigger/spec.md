## ADDED Requirements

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
