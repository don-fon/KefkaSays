## ADDED Requirements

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
