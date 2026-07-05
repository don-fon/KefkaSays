## MODIFIED Requirements

### Requirement: Output spans may omit title

Timeline output spans SHALL be valid without a title when their timing and content are otherwise valid.

#### Scenario: Span output uses icon and rule text

- **GIVEN** an output has `start` and `resolve`
- **AND** the output title is empty
- **AND** the output has valid rules and/or buff icons
- **WHEN** timeline config validation runs
- **THEN** validation succeeds for the titleless span
