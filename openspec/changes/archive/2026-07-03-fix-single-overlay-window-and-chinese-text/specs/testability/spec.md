## ADDED Requirements

### Requirement: Tests cover shell topology and text corruption
The automated test suite SHALL include focused checks that the UI shell uses one overlay window and that official text data is not corrupted.

#### Scenario: Single shell structure test
- **WHEN** the WPF shell composition is tested
- **THEN** the test verifies one top-level overlay shell hosts all four regions

#### Scenario: Mojibake regression test
- **WHEN** official config and output rules are tested
- **THEN** the tests fail if user-facing text contains known mojibake markers or replacement characters
