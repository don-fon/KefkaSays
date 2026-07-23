## ADDED Requirements

### Requirement: Timeline declares reusable buff icons
The timeline config SHALL support a top-level `buffIcons` map from buff id to relative icon path.

#### Scenario: Buff icon path is configured
- **WHEN** the timeline declares `buffIcons.acceleration-bomb`
- **THEN** the config exposes the configured relative icon path for that id

### Requirement: Mechanics reference buff icons
Mechanics SHALL support a `buffs` list of buff icon ids.

#### Scenario: Mechanic display state includes buff icons
- **WHEN** a visible mechanic references configured buff ids
- **THEN** the mechanic card state includes those buff icon ids and paths in timeline order

### Requirement: Buff icon references are validated
Timeline validation SHALL reject invalid buff icon configuration.

#### Scenario: Mechanic references unknown buff icon
- **WHEN** a mechanic `buffs` entry does not exist in `buffIcons`
- **THEN** validation fails with an unknown buff icon error

#### Scenario: Buff icon path is absolute
- **WHEN** a `buffIcons` entry uses a rooted or absolute path
- **THEN** validation fails with a relative path error

### Requirement: Mechanic card renders buff icons
The overlay SHALL render a mechanic's configured buff icons next to the mechanic title.

#### Scenario: Phase and input state remain independent
- **WHEN** a mechanic card has buff icons
- **THEN** existing mechanic phase and input state remain available unchanged
