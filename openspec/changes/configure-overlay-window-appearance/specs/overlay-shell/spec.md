## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Overlay window appearance comes from config
- **WHEN** the overlay shell is created
- **THEN** its width, height, and opacity are applied from `display.overlayWidth`, `display.overlayHeight`, and `display.overlayOpacity`
- **AND** the existing 2x2 region layout remains unchanged
