## ADDED Requirements

### Requirement: Output TTS callouts
The system SHALL provide optional text-to-speech callouts for output events.

#### Scenario: Triggered output is spoken once
- **WHEN** TTS is enabled and an output display state is triggered
- **THEN** the application speaks the output's displayed rule text once

#### Scenario: Excluded output is not spoken
- **WHEN** an output id is listed in `tts.excludedOutputIds`
- **THEN** the application does not speak that output

#### Scenario: Disabled TTS is silent
- **WHEN** `tts.enabled` is false
- **THEN** no output callouts are spoken
