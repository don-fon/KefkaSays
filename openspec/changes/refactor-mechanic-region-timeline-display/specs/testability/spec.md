## ADDED Requirements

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
