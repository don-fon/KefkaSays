## ADDED Requirements

### Requirement: Mechanic cards expose timeline phase
Mechanic cards SHALL expose whether they are upcoming, current, or past based on logical time relative to mechanic start and resolve time.

#### Scenario: Upcoming mechanic card
- **WHEN** logical time is before a visible mechanic's start time
- **THEN** the mechanic card phase is `Upcoming`

#### Scenario: Current mechanic card
- **WHEN** logical time is at or after mechanic start and before mechanic resolve
- **THEN** the mechanic card phase is `Current`

#### Scenario: Past mechanic card
- **WHEN** logical time is at or after mechanic resolve and the mechanic has no enabled incomplete inputs
- **THEN** the mechanic card phase is `Past`

#### Scenario: Resolved mechanic with pending enabled input remains current
- **WHEN** logical time is at or after mechanic resolve and the mechanic has an enabled incomplete input
- **THEN** the mechanic card phase is `Current`

#### Scenario: Late completed input controls post-resolve retention
- **WHEN** a mechanic input is completed after the mechanic resolve time
- **THEN** the mechanic card remains visible until the configured keep-after duration has elapsed after that input completion

### Requirement: Mechanic card phases have distinct styles
The overlay SHALL render upcoming, current, and past mechanic cards with distinct visual styles.

#### Scenario: Phase style state reaches WPF
- **WHEN** a mechanic card view model is refreshed
- **THEN** it exposes a stable phase style value for WPF triggers
