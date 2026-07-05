## ADDED Requirements

### Requirement: Output icons render inline with text

Output cards SHALL render configured buff icons on the same row as output text.

#### Scenario: Output has icons and no title

- **GIVEN** an output has configured buff icons
- **AND** the output title is empty
- **WHEN** the output is displayed
- **THEN** no title row is shown
- **AND** the icons are displayed inline with the output text
