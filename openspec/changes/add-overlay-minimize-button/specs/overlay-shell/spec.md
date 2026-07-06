## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Overlay can be minimized from the shell
- **WHEN** the overlay shell is visible
- **THEN** a compact minimize button is available on the overlay
- **AND** activating it minimizes the overlay window without closing the application
- **AND** the minimized overlay can be restored from the taskbar

#### Scenario: Minimize button does not change combat region layout
- **WHEN** the minimize button is rendered
- **THEN** the Exdeath, Chaos, Kefka, and output regions remain in the existing contiguous 2x2 grid
