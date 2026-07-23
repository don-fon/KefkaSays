# output-region-display Specification

## Purpose
This specification captures output region display, event lifecycle, card limits, phase styling, and output icon behavior for KefkaSays.

## Requirements

### Requirement: Final output display lifecycle
The system SHALL display outputs from `display.outputShowBeforeSeconds` before target time until `display.outputKeepAfterSeconds` after target time.

#### Scenario: Output progress shrinks to zero
- **WHEN** an output becomes visible before its target time
- **THEN** its progress bar starts full and continuously shrinks to empty at the target time

#### Scenario: Output triggers once
- **WHEN** logical time reaches an output target
- **THEN** the output trigger effect and log event happen once for that output

### Requirement: Official outputs use an extended visibility window
The official timeline configuration SHALL display output entries from at least 10 seconds before their target time until at least 5 seconds after their target time.

#### Scenario: Output appears ten seconds early
- **WHEN** logical time is exactly 10 seconds before an official output target time
- **THEN** that output can be visible in the output region

#### Scenario: Output remains five seconds after target
- **WHEN** logical time is exactly 5 seconds after an official output target time
- **THEN** that output can remain visible in the output region

### Requirement: Non-cast judgement events display in output region
Official non-cast judgement events SHALL be configured as bottom-right output entries using literal output text.

#### Scenario: Allagan field judgement appears as output
- **WHEN** the official timeline reaches the `01:04.000` judgement event
- **THEN** the output region can display `亚拉戈领域 / 超越死亡`

#### Scenario: Compression judgement appears with decision output
- **WHEN** the official timeline reaches the `01:09.000` compression judgement event
- **THEN** the output region can display `压缩水 / 叉形闪电 / 加速度炸弹` along with the configured decision output lines

#### Scenario: Instant water judgement appears as output
- **WHEN** the official timeline reaches the `01:52.000` judgement event
- **THEN** the output region can display `混沌之水判定`

### Requirement: Output region displays all visible outputs
The bottom-right output region SHALL render every output currently returned by the output lifecycle tracker.

#### Scenario: Overlapping outputs are both visible
- **WHEN** two output display windows overlap
- **THEN** the output region exposes both output items for rendering

#### Scenario: Each visible output keeps its own progress
- **WHEN** multiple outputs are visible
- **THEN** each output item exposes the progress value for its own target time

### Requirement: Outputs reference buff icons
Outputs SHALL support a `buffs` list of buff icon ids using the shared top-level `buffIcons` map.

#### Scenario: Output display state includes buff icons
- **WHEN** a visible output references configured buff ids
- **THEN** the output display state includes those buff icon ids and paths in timeline order

### Requirement: Output buff icon references are validated
Timeline validation SHALL reject invalid output buff icon references.

#### Scenario: Output references unknown buff icon
- **WHEN** an output `buffs` entry does not exist in `buffIcons`
- **THEN** validation fails with an unknown buff icon error

### Requirement: Output entries render buff icons
The overlay SHALL render an output's configured buff icons in the output entry.

#### Scenario: Output text remains visible
- **WHEN** an output entry has buff icons
- **THEN** the output text remains visible with its existing phase style

### Requirement: Output entries expose target phase
Output entries SHALL expose whether they are upcoming, current, or past based on logical time relative to their target time.

#### Scenario: Upcoming output entry
- **WHEN** logical time is before an output target time
- **THEN** the output phase is `Upcoming`

#### Scenario: Current output entry
- **WHEN** logical time is at or after the output target time and within the current emphasis window
- **THEN** the output phase is `Current`

#### Scenario: Past output entry
- **WHEN** logical time is after the current emphasis window but still inside the output retention window
- **THEN** the output phase is `Past`

### Requirement: Current output is visually dominant
The output region SHALL render current output entries with stronger emphasis than upcoming or past entries.

#### Scenario: Multiple phases visible together
- **WHEN** upcoming, current, and past output entries are visible together
- **THEN** each entry exposes a distinct phase style and the current entry is visually strongest

### Requirement: Output region limits visible cards

The output region SHALL display no more than `display.maxCardsPerRegion` output cards at one time.

#### Scenario: More outputs overlap than the region can fit

- **GIVEN** three output events are visible at the same logical time
- **AND** `display.maxCardsPerRegion` is `2`
- **WHEN** output display state is requested
- **THEN** only two output cards are returned
- **AND** current output cards are preferred over upcoming output cards
- **AND** upcoming output cards are preferred over past output cards

### Requirement: Output icons render inline with text

Output cards SHALL render configured buff icons on the same row as output text.

#### Scenario: Output has icons and no title

- **GIVEN** an output has configured buff icons
- **AND** the output title is empty
- **WHEN** the output is displayed
- **THEN** no title row is shown
- **AND** the icons are displayed inline with the output text

### Requirement: Outputs support timed spans
Outputs SHALL support a span form with `title`, `start`, and `resolve` instead of `at`.

#### Scenario: Span output becomes visible before start
- **WHEN** logical time is inside the configured output show-before window before `start`
- **THEN** the span output is visible with phase `Upcoming`

#### Scenario: Span output is current during its duration
- **WHEN** logical time is at or after `start` and before `resolve`
- **THEN** the span output is visible with phase `Current`
- **AND** progress reflects elapsed duration from `start` to `resolve`

#### Scenario: Span output is retained after resolve
- **WHEN** logical time is after `resolve` but inside the output keep-after window
- **THEN** the span output is visible with phase `Past`

### Requirement: Instant outputs remain supported
Outputs with `at` SHALL keep existing instant output behavior.

#### Scenario: Existing instant output
- **WHEN** an output has `at`
- **THEN** it uses the existing target-time visibility and phase rules

### Requirement: Output time shape is validated
Timeline validation SHALL require each output to provide either `at` or both `start` and `resolve`.

#### Scenario: Output has both instant and span fields
- **WHEN** an output declares `at` and `start` or `resolve`
- **THEN** validation fails

#### Scenario: Span output has invalid time order
- **WHEN** a span output has `resolve` at or before `start`
- **THEN** validation fails
