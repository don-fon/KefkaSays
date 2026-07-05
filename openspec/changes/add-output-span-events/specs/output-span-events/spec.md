## ADDED Requirements

### Requirement: Outputs support timed spans
Outputs SHALL support a span form with `title`, `start`, and `resolve` instead of `at`.

#### Scenario: Span output becomes visible before start
- **WHEN** logical time is inside the configured output show-before window before `start`
- **THEN** the span output is visible with phase `Upcoming`

#### Scenario: Span output is current during its duration
- **WHEN** logical time is at or after `start` and before `resolve`
- **THEN** the span output is visible with phase `Current`
- **AND** progress reflects elapsed duration from `start` to `resolve`

#### Scenario: Span output is retained after resolve
- **WHEN** logical time is after `resolve` but inside the output keep-after window
- **THEN** the span output is visible with phase `Past`

### Requirement: Instant outputs remain supported
Outputs with `at` SHALL keep existing instant output behavior.

#### Scenario: Existing instant output
- **WHEN** an output has `at`
- **THEN** it uses the existing target-time visibility and phase rules

### Requirement: Output time shape is validated
Timeline validation SHALL require each output to provide either `at` or both `start` and `resolve`.

#### Scenario: Output has both instant and span fields
- **WHEN** an output declares `at` and `start` or `resolve`
- **THEN** validation fails

#### Scenario: Span output has invalid time order
- **WHEN** a span output has `resolve` at or before `start`
- **THEN** validation fails
