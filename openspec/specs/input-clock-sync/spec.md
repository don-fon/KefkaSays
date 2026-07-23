# input-clock-sync Specification

## Purpose
This specification captures combat clock startup, synchronization, correction, and auto-reset behavior for KefkaSays.

## Requirements

### Requirement: Timeline completion resets the session
The overlay SHALL reset to the armed initial state after all configured timeline mechanics and outputs have ended.

#### Scenario: Timeline reaches end
- **WHEN** logical time is after the latest configured mechanic/output end plus its retention window
- **THEN** auto-reset policy requests a reset

### Requirement: Early accidental input inactivity resets the session
The overlay SHALL reset after accidental early input inactivity.

#### Scenario: One early input idles too long
- **WHEN** the clock is running
- **AND** exactly one accepted input exists
- **AND** logical time is more than 30 seconds after the latest accepted input
- **THEN** auto-reset policy requests a reset

#### Scenario: Two early inputs idle too long
- **WHEN** the clock is running
- **AND** exactly two accepted inputs exist
- **AND** logical time is more than 30 seconds after the latest accepted input
- **THEN** auto-reset policy requests a reset

#### Scenario: More than two inputs do not use accidental reset
- **WHEN** three or more accepted inputs exist
- **THEN** accidental input inactivity does not request reset

### Requirement: Reset clears output lifecycle
Auto reset SHALL clear input state, clock state, sync state, and output lifecycle trigger state.

#### Scenario: Auto reset applied
- **WHEN** an auto reset is applied
- **THEN** the clock returns to the configured initial armed time
- **AND** accepted inputs are cleared
- **AND** output trigger state is cleared

### Requirement: Early-input idle reset uses real elapsed time

The system SHALL reset possible accidental starts when only one or two inputs have been accepted and no additional input is accepted for 30 seconds of real elapsed time.

#### Scenario: Logical time is held by a missing input

- **GIVEN** the clock is running
- **AND** one input has been accepted
- **AND** logical time is held because the next input is overdue
- **WHEN** 30 seconds of monotonic time pass without another accepted input
- **THEN** the system requests an early-input idle reset

### Requirement: Timeline starts frozen
The system SHALL initialize or reset the logical timeline to `00:15.000` in `Armed` state and keep it frozen until the first valid input.

#### Scenario: Startup time is frozen
- **WHEN** the application starts
- **THEN** logical time is `00:15.000` and does not advance before a valid input

#### Scenario: Invalid input does not start the clock
- **WHEN** an invalid click, repeated key event, or locked input occurs
- **THEN** the logical clock remains frozen

### Requirement: First valid input starts the clock
The first valid input SHALL be recorded at logical time `00:15.000` and then start the timer.

#### Scenario: First valid input sequence
- **WHEN** the first valid input is submitted
- **THEN** the system records the input at `00:15.000`, writes the input log event, starts the timer, and refreshes current input state

### Requirement: Shared keyboard and mouse business path
Keyboard and mouse inputs SHALL enter the same business method `SubmitInput(InputSide side, InputSource source)`.

#### Scenario: Keyboard and mouse produce equivalent state
- **WHEN** PageUp and a left-option mouse click are submitted for the same active input
- **THEN** both paths produce the same accepted input value except for `InputSource`

### Requirement: Low-level keyboard hook remains lightweight
The keyboard hook SHALL handle only PageUp/PageDown, ignore long-press repeats, avoid direct UI updates, avoid direct file writes, and avoid recording other keys.

#### Scenario: Repeated PageUp is filtered
- **WHEN** the operating system emits repeated PageUp events from a long press
- **THEN** only the first valid key event can submit input

### Requirement: Global input order is enforced
The system SHALL allow submission only for the incomplete, enabled input item with the smallest global `order`.

#### Scenario: Later input cannot bypass earlier input
- **WHEN** an input with a higher order is clicked before the active lower-order input is complete
- **THEN** the higher-order input is rejected and the lower-order input remains active

### Requirement: Late observations remain accepted
The system SHALL accept late player observations without auto-skipping or inferring missing inputs.

#### Scenario: Timed-out input still waits
- **WHEN** an enabled input remains incomplete after its expected observation window
- **THEN** it remains the active input until the player submits it

### Requirement: Later inputs can apply bounded smooth correction
The system SHALL apply limited smooth timeline correction only for non-first inputs outside the reasonable observation delay window.

#### Scenario: Reasonable delay does not correct
- **WHEN** a later input is submitted between `anchorTime` and `anchorTime + maxInputDelaySeconds`
- **THEN** no time correction is scheduled

#### Scenario: Correction is clamped
- **WHEN** a later input requires correction beyond configured limits
- **THEN** single-input correction is clamped to `maxCorrectionPerInputSeconds` and total correction is clamped to `maxTotalCorrectionSeconds`

#### Scenario: Logical time never moves backward
- **WHEN** smooth correction is applied
- **THEN** the exposed logical timeline never decreases

#### Scenario: Same enable time uses earliest order as sync anchor
- **WHEN** multiple input rows share the same `enableAt`
- **THEN** only the row with the earliest global order participates as the correction anchor

### Requirement: Early accepted inputs fast-forward logical time

When an accepted input is submitted before its sync anchor, the system SHALL immediately advance logical time to that anchor.

#### Scenario: Later input is submitted before cast start

- **GIVEN** the clock is running
- **AND** the current input is available before its `enableAt`
- **WHEN** the input is accepted before `enableAt`
- **THEN** logical time advances to `enableAt`
- **AND** the fast-forward is not applied as a slow smooth correction

#### Scenario: First input is submitted before its anchor

- **GIVEN** the clock is armed
- **AND** the first current input is available before its `enableAt`
- **WHEN** the input is accepted
- **THEN** the clock starts and logical time advances to `enableAt`

### Requirement: Missing current input delays the running clock

When the current required input is overdue, the system SHALL delay logical time until that input is submitted.

#### Scenario: Current mechanic-start input is missing after resolve

- **GIVEN** the clock is running
- **AND** the current input opened at mechanic start
- **AND** the current input remains unanswered after mechanic resolve
- **WHEN** the refresh loop evaluates missing input delay
- **THEN** logical time stops advancing

#### Scenario: Held clock resumes after input

- **GIVEN** logical time is held because the current input is overdue
- **WHEN** that input is submitted
- **THEN** the clock resumes from the held logical time

### Requirement: Later inputs can schedule bounded clock correction

Later accepted inputs SHALL schedule smooth bounded correction when the observed logical time falls outside that input's configured on-time window.

#### Scenario: Mechanic-start input is accepted before resolve

- **GIVEN** an input opens at the same time as its mechanic starts
- **AND** the input is not the first accepted input
- **WHEN** the input is submitted before the mechanic resolve time
- **THEN** no clock correction is scheduled

#### Scenario: Mechanic-start input is accepted after resolve

- **GIVEN** an input opens at the same time as its mechanic starts
- **AND** the input is not the first accepted input
- **WHEN** the input is submitted after the mechanic resolve time
- **THEN** negative clock correction is scheduled, subject to correction clamps

#### Scenario: Post-start input keeps delay window

- **GIVEN** an input opens after its mechanic starts
- **AND** the input is not the first accepted input
- **WHEN** the input is submitted before `enableAt + maxInputDelaySeconds`
- **THEN** no clock correction is scheduled

### Requirement: Input clock synchronization
The system SHALL use accepted input timing to correct the fight clock when synchronization is enabled.

#### Scenario: Late input applies full correction
- **WHEN** an accepted input arrives after its configured sync window
- **THEN** the system applies the full calculated correction immediately

#### Scenario: Negative correction does not move displayed time backward
- **WHEN** the full correction is negative
- **THEN** the displayed logical time does not move backward
- **AND** the clock resumes advancing once real time catches up

### Requirement: Simplified Input Timing
Input timing SHALL use immediate clock start and early-input fast-forward without retaining obsolete scheduled correction calculations.

#### Scenario: Early input is submitted before its anchor
- **WHEN** an enabled input is submitted before its configured anchor time
- **THEN** the clock fast-forwards to that anchor
- **AND** no scheduled correction is produced

#### Scenario: Late input is submitted
- **WHEN** an input is submitted after its configured timing window
- **THEN** the clock continues from the current logical time
- **AND** no negative correction or progress freeze is scheduled
