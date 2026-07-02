## ADDED Requirements

### Requirement: Single JSONC timeline configuration
The system SHALL load mechanics, outputs, clock settings, hotkeys, sync settings, display settings, regions, TTS, and image settings from one `Config/timeline.jsonc` file.

#### Scenario: Default config contains expected top-level sections
- **WHEN** `Config/timeline.jsonc` is loaded
- **THEN** it contains `version`, `name`, `clock`, `hotkeys`, `sync`, `display`, `regions`, `mechanics`, `outputs`, `tts`, and `images`

### Requirement: Startup configuration validation
The system SHALL validate the timeline configuration before allowing a combat session to run.

#### Scenario: Unknown output input reference blocks startup
- **WHEN** an output rule references an input id that does not exist
- **THEN** validation fails before the app enters an active combat session

#### Scenario: Duplicate input ids block startup
- **WHEN** two input entries use the same `id`
- **THEN** validation fails before the app enters an active combat session

### Requirement: Input ids are stable global keys
Each input `id` SHALL be globally unique and SHALL be used as runtime state key, output rule reference key, undo target, log identifier, and test identifier.

#### Scenario: Runtime stores input by id
- **WHEN** an input is accepted
- **THEN** the resulting state can be retrieved by that input id

### Requirement: Input labels are generated
Input configuration SHALL NOT require a separate `label`; display text SHALL be generated from left and right option text.

#### Scenario: Truth input renders from options
- **WHEN** an input has left text `真` and right text `假`
- **THEN** its generated display text is `真 / 假`

### Requirement: Visual tuning stays outside timeline data
The timeline configuration SHALL NOT contain pure visual parameters such as progress colors, animation thresholds, pulse speed, border thickness, font size, fade animation, or card scale ratio.

#### Scenario: Config loader ignores style-only decisions
- **WHEN** visual styles are changed
- **THEN** timeline data and output rule semantics remain unchanged
