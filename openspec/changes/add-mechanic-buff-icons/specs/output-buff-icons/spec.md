## ADDED Requirements

### Requirement: Outputs reference buff icons
Outputs SHALL support a `buffs` list of buff icon ids using the shared top-level `buffIcons` map.

#### Scenario: Output display state includes buff icons
- **WHEN** a visible output references configured buff ids
- **THEN** the output display state includes those buff icon ids and paths in timeline order

### Requirement: Output buff icon references are validated
Timeline validation SHALL reject invalid output buff icon references.

#### Scenario: Output references unknown buff icon
- **WHEN** an output `buffs` entry does not exist in `buffIcons`
- **THEN** validation fails with an unknown buff icon error

### Requirement: Output entries render buff icons
The overlay SHALL render an output's configured buff icons in the output entry.

#### Scenario: Output text remains visible
- **WHEN** an output entry has buff icons
- **THEN** the output text remains visible with its existing phase style
