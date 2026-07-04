## ADDED Requirements

### Requirement: Output region displays all visible outputs
The bottom-right output region SHALL render every output currently returned by the output lifecycle tracker.

#### Scenario: Overlapping outputs are both visible
- **WHEN** two output display windows overlap
- **THEN** the output region exposes both output items for rendering

#### Scenario: Each visible output keeps its own progress
- **WHEN** multiple outputs are visible
- **THEN** each output item exposes the progress value for its own target time
