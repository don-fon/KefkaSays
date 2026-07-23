## MODIFIED Requirements

### Requirement: Ordered timeline input
The system SHALL accept timeline inputs in configured order for keyboard hotkeys and normal current-input submissions.

#### Scenario: Mouse can edit a completed visible input
- **WHEN** an input row already has a selected option
- **AND** the user clicks either option in that row with the mouse
- **THEN** the stored input value is replaced with the clicked option
- **AND** keyboard current-input ordering remains unchanged
- **AND** the edit does not schedule timeline synchronization correction
