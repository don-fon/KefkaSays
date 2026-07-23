# testability Specification

## Purpose
This specification captures testability and test isolation behavior for KefkaSays.

## Requirements

### Requirement: Core services support virtual time
Core timeline and output services SHALL use replaceable time abstractions so tests can jump to arbitrary logical times.

#### Scenario: Test advances directly to output time
- **WHEN** a test sets virtual time to an output target
- **THEN** output evaluation can be asserted without waiting for real time

### Requirement: Core automated tests cover timeline behavior
The test suite SHALL cover initial freeze, first-input start, shared keyboard/mouse results, input order, long-press filtering, reset, and official configuration validation.

#### Scenario: Reset freezes again
- **WHEN** reset is invoked after input has started the clock
- **THEN** input state is cleared and logical time returns to frozen `00:15.000`

### Requirement: Output and sync tests cover combinations
The test suite SHALL cover all official output rule combinations, missing-input prompts, correction limits, correction smoothing, and one-time output triggers.

#### Scenario: Missing prompt test uses generated text
- **WHEN** an output references a missing `chaos1-truth` input
- **THEN** the test asserts the generated prompt uses the mechanic title and `真 / 假` option text

### Requirement: Replay tests validate reconstructability
The test suite SHALL prove that session logs can rebuild final input state and output results.

#### Scenario: Replay matches original final state
- **WHEN** a recorded test session is replayed
- **THEN** reconstructed inputs and outputs match the original session result

### Requirement: UI tests stay focused
UI automation SHALL verify key workflows without strict pixel-level screenshot comparison.

#### Scenario: UI accepts active mouse option
- **WHEN** a UI automation test clicks the active option button
- **THEN** the bound view model records the expected input through the shared coordinator

### Requirement: Tests cover shell topology and text corruption
The automated test suite SHALL include focused checks that the UI shell uses one overlay window and that official text data is not corrupted.

#### Scenario: Single shell structure test
- **WHEN** the WPF shell composition is tested
- **THEN** the test verifies one top-level overlay shell hosts all four regions

#### Scenario: Mojibake regression test
- **WHEN** official config and output rules are tested
- **THEN** the tests fail if user-facing text contains known mojibake markers or replacement characters

### Requirement: Tests cover mechanic card projection
The automated tests SHALL cover timeline-to-card projection, progress movement, option button text, and multi-card region display.

#### Scenario: Core projection test shows multiple cards
- **WHEN** logical time is inside overlapping display windows for two mechanics in one region
- **THEN** a core test verifies both cards are returned in display order

#### Scenario: WPF view model test exposes option text on commands
- **WHEN** the active input is `真 / 假`
- **THEN** a WPF/view-model test verifies button text contains `真` and `假` without hotkey prefixes

#### Scenario: WPF view model preserves button identity across refresh
- **WHEN** the mechanic card structure is unchanged across a timer refresh
- **THEN** a WPF/view-model test verifies the existing card and input row view models are reused

### Requirement: Current Validation Scripts
Repository validation scripts SHALL validate active OpenSpec changes instead of only validating an obsolete fixed change id.

#### Scenario: Test script runs
- **WHEN** the test script is executed
- **THEN** it validates every active OpenSpec change before running tests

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
