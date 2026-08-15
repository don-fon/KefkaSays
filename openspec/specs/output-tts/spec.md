# output-tts Specification

## Purpose
This specification captures the current output-tts behavior for KefkaSays.

## Requirements

### Requirement: Output TTS callouts
The system SHALL provide optional text-to-speech callouts for output events.

#### Scenario: Official TTS countdown is ten seconds
- **WHEN** the official timeline configuration is loaded
- **THEN** `tts.countdownSeconds` is `10`

#### Scenario: TTS volume is configurable
- **WHEN** `tts.volume` is configured between 0 and 100
- **THEN** the application applies that value to speech playback volume

#### Scenario: TTS repeat count is configurable
- **WHEN** an output TTS callout is triggered
- **THEN** the application speaks the callout `tts.repeatCount` total times

#### Scenario: TTS repeat interval is configurable
- **WHEN** `tts.repeatCount` is greater than 1
- **THEN** the application waits `tts.repeatIntervalSeconds` between repeated callouts
