## MODIFIED Requirements

### Requirement: Input clock synchronization
The system SHALL start the timeline clock when the first valid input is accepted.

#### Scenario: Clock start mode is fixed
- **WHEN** the application loads a timeline config
- **THEN** no `clock.startMode` setting is required
- **AND** the clock remains armed until the first valid input is accepted
