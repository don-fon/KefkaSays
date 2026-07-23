# game-text Specification

## Purpose
This specification captures the current game-text behavior for KefkaSays.

## Requirements

### Requirement: Game Text Output Channel
The system SHALL trigger configured game text operations when an output lifecycle item becomes triggered.

#### Scenario: Triggered output can send text to game
- **WHEN** `gameText.enabled` is true
- **AND** an output display item becomes triggered
- **AND** the output id is not excluded by `gameText.excludedOutputIds`
- **THEN** the app executes the configured `gameText.operations` in order
- **AND** each text operation replaces `{text}` with the generated output text

#### Scenario: Disabled game text sends nothing
- **WHEN** `gameText.enabled` is false
- **AND** an output display item becomes triggered
- **THEN** no game text operations are executed

#### Scenario: Game text can split multiline output
- **WHEN** `gameText.enabled` is true
- **AND** `gameText.splitLines` is true
- **AND** a triggered output generates multiple non-empty text lines
- **THEN** the app executes the configured `gameText.operations` once per line
- **AND** each text operation replaces `{text}` with the current line

#### Scenario: Game text can keep multiline output as one message
- **WHEN** `gameText.enabled` is true
- **AND** `gameText.splitLines` is false
- **THEN** the app executes the configured `gameText.operations` once using the full generated output text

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

### Requirement: Game Text Diagnostics
The system SHALL record diagnostic session log events when triggered game text output is processed.

#### Scenario: Triggered text output is logged
- **WHEN** an output triggers game text sending
- **THEN** the session log records the output id and generated text
- **AND** the session log records whether each message was sent or failed

### Requirement: Game Text Paste Sending
The system SHALL send configured text operations by pasting the resolved text into the active foreground target.

#### Scenario: Text operation sends stable paste command
- **WHEN** a game text operation of type `text` is executed
- **THEN** the resolved text is placed on the clipboard with retry for temporary clipboard contention
- **AND** a keyboard paste command is sent with human-like delays between key transitions
- **AND** the resolved text remains available on the clipboard after the paste command

### Requirement: Native Keyboard Input Structure
The system SHALL pass a native-compatible `INPUT` structure to Win32 keyboard simulation calls.

#### Scenario: Keyboard input uses native union layout
- **WHEN** game text sends key or paste keyboard input
- **THEN** the `SendInput` call receives an `INPUT` structure with the native union layout and expected platform size
- **AND** failures include Win32 last-error details in diagnostics
