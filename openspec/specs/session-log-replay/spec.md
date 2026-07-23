# session-log-replay Specification

## Purpose
This specification captures the current session-log-replay behavior for KefkaSays.

## Requirements

### Requirement: Session directory is created for each run
The system SHALL create a unique `Logs/Sessions/<session-id>/` directory for every application run.

#### Scenario: Session files are initialized
- **WHEN** a new session starts
- **THEN** the session directory contains `session.jsonl`, `config.snapshot.jsonc`, and a `Screenshots/` directory

### Requirement: JSONL is the authoritative event record
`session.jsonl` SHALL be the only state and event record needed to reconstruct session behavior.

#### Scenario: Log event contains required fields
- **WHEN** any event is written
- **THEN** it includes `sequence`, `eventType`, `utcTime`, `monotonicMs`, `timelineMs`, `clockState`, and `payload`

#### Scenario: PageUp and PageDown are logged without other keys
- **WHEN** keyboard events are logged
- **THEN** only PageUp/PageDown raw events and internal app events are recorded

### Requirement: Important runtime events are logged
The system SHALL log session start/end, config load/validation, PageUp/PageDown events, mouse clicks, input accept/reject/undo, clock start/pause/resume/reset, sync calculation/application, mechanic display changes, output calculation/display/trigger, TTS/image status, unhandled exceptions, and periodic state snapshots.

#### Scenario: Accepted input is replayable
- **WHEN** an input is accepted
- **THEN** the log contains enough data to reconstruct the input id, selected value, source, and logical time

### Requirement: Shutdown writes final state
The system SHALL write final state on normal exit and exception state on unhandled exceptions.

#### Scenario: Normal shutdown
- **WHEN** the application exits normally
- **THEN** it writes final `StateSnapshot`, writes `SessionEnded`, flushes, and closes the log

#### Scenario: Unhandled exception
- **WHEN** an unhandled exception occurs
- **THEN** it writes `UnhandledException` with current state snapshot in payload and flushes immediately

### Requirement: Replay reconstructs state and outputs
The replay service SHALL reconstruct final input state and output results from `session.jsonl` and `config.snapshot.jsonc`.

#### Scenario: Replay after config changes
- **WHEN** current `Config/timeline.jsonc` differs from a recorded session snapshot
- **THEN** replay uses the recorded `config.snapshot.jsonc`
