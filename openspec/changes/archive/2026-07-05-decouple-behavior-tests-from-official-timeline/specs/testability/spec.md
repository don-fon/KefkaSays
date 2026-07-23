## ADDED Requirements

### Requirement: Behavior tests use isolated timeline configs
Behavior tests SHALL construct minimal in-memory `TimelineConfig` objects for the behavior under test instead of loading `Config/timeline.jsonc`.

#### Scenario: Timeline display behavior test
- **WHEN** a test verifies mechanic card progress, phases, inputs, or buffs
- **THEN** it uses an in-memory config fixture

#### Scenario: Output behavior test
- **WHEN** a test verifies output rule evaluation, output lifecycle, output phases, or output buffs
- **THEN** it uses an in-memory config fixture

### Requirement: Official timeline tests remain explicit
Tests that load `Config/timeline.jsonc` SHALL be named and scoped as official timeline validation or official timeline content checks.

#### Scenario: Official timeline changes
- **WHEN** `Config/timeline.jsonc` changes valid product data
- **THEN** isolated behavior tests do not fail because of that content change
