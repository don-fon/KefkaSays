## ADDED Requirements

### Requirement: Default quadrants fit two mechanic cards
The default overlay shell layout SHALL allocate enough vertical space for each mechanic quadrant to show two mechanic cards without clipping normal card content.

#### Scenario: Shell opens with taller default height
- **WHEN** the overlay shell XAML is loaded
- **THEN** its default height is at least 560 pixels

#### Scenario: Mechanic card chrome is compact
- **WHEN** mechanic cards render inside a region
- **THEN** title, card, progress, and button spacing use compact dimensions suitable for two visible cards

#### Scenario: Two-by-two layout remains contiguous
- **WHEN** the overlay shell XAML is loaded
- **THEN** it still uses two rows and two columns with no gaps between the four regions
