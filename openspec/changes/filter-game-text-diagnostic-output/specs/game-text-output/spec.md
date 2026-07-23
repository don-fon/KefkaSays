## ADDED Requirements

### Requirement: Diagnostic Output Lines Are Not Sent
Game text and TTS sending SHALL omit output lines marked as diagnostic while preserving normal overlay output display.

#### Scenario: Diagnostic line is omitted from external output
- **WHEN** a triggered output contains both normal output lines and diagnostic output lines
- **THEN** game text and TTS sending send only the normal output lines
- **AND** it does not infer diagnostics from display text content

#### Scenario: Diagnostic-only output is skipped
- **WHEN** a triggered output contains only generated diagnostic lines
- **THEN** game text sending does not execute configured key or text operations for that output
- **AND** TTS does not speak that output
