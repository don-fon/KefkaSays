## ADDED Requirements

### Requirement: Native Keyboard Input Structure
The system SHALL pass a native-compatible `INPUT` structure to Win32 keyboard simulation calls.

#### Scenario: Keyboard input uses native union layout
- **WHEN** game text sends key or paste keyboard input
- **THEN** the `SendInput` call receives an `INPUT` structure with the native union layout and expected platform size
- **AND** failures include Win32 last-error details in diagnostics
