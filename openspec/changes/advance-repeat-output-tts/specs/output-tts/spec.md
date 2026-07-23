## MODIFIED Requirements

### Requirement: Output TTS callouts
The system SHALL provide optional text-to-speech callouts for output events.

#### Scenario: Output is spoken before target
- **WHEN** TTS is enabled and an output is within `tts.countdownSeconds` of its target or resolve time
- **THEN** the application speaks the output's displayed rule text

#### Scenario: Output callout is repeated once
- **WHEN** an output TTS callout is triggered
- **THEN** the application queues the same spoken text twice
