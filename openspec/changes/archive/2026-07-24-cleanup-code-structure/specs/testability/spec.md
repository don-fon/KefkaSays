## ADDED Requirements

### Requirement: Current Validation Scripts
Repository validation scripts SHALL validate active OpenSpec changes instead of only validating an obsolete fixed change id.

#### Scenario: Test script runs
- **WHEN** the test script is executed
- **THEN** it validates every active OpenSpec change before running tests
