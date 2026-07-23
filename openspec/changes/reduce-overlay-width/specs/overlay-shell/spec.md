## MODIFIED Requirements

### Requirement: Single floating overlay window
The system SHALL provide one independent WPF floating overlay shell that contains four corner regions for Exdeath, Chaos, Kefka, and final output.

#### Scenario: Overlay shell uses reduced default width
- **WHEN** the overlay shell is created
- **THEN** its default width is approximately 70% of the previous 760-pixel width
- **AND** the existing 2x2 region layout remains unchanged
