## MODIFIED Requirements

### Requirement: Timeline config loading
The system SHALL load timeline configuration without requiring top-level metadata fields.

#### Scenario: Metadata fields are not required
- **WHEN** the timeline config omits `version` and `name`
- **THEN** the config validates successfully if all behavioral settings are valid
