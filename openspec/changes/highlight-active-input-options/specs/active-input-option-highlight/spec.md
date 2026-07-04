## ADDED Requirements

### Requirement: Active input options are highlighted
The overlay SHALL visually distinguish option buttons for the currently actionable input row from inactive input rows.

#### Scenario: Current input row is highlighted
- **WHEN** an input row is the current active input
- **THEN** both option buttons for that row expose active highlight state and remain executable

#### Scenario: Inactive input row is subdued
- **WHEN** an input row is not the current active input
- **THEN** its option buttons do not expose active highlight state and are not executable
