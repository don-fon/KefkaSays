## ADDED Requirements

### Requirement: Official outputs use an extended visibility window
The official timeline configuration SHALL display output entries from at least 10 seconds before their target time until at least 5 seconds after their target time.

#### Scenario: Output appears ten seconds early
- **WHEN** logical time is exactly 10 seconds before an official output target time
- **THEN** that output can be visible in the output region

#### Scenario: Output remains five seconds after target
- **WHEN** logical time is exactly 5 seconds after an official output target time
- **THEN** that output can remain visible in the output region
