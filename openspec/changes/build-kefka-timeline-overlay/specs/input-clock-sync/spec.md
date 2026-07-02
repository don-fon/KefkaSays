## ADDED Requirements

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
