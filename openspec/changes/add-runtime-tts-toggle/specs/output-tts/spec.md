## MODIFIED Requirements

### Requirement: Output TTS callouts
The system SHALL provide optional text-to-speech callouts for output events.

#### Scenario: Runtime TTS toggle disables speech
- **WHEN** the user turns off the overlay TTS toggle
- **THEN** triggered outputs are not spoken

#### Scenario: Runtime TTS toggle enables speech
- **WHEN** the user turns on the overlay TTS toggle
- **THEN** triggered non-excluded outputs are spoken
