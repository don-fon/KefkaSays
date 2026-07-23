# output-rules Specification

## Purpose
This specification captures the current output-rules behavior for KefkaSays.

## Requirements

### Requirement: Supported output rule types
The system SHALL evaluate `map`, `conditionalMap`, and `literal` output rules.

#### Scenario: Map rule uses one input
- **WHEN** a `map` rule references an input value present in state
- **THEN** the rule returns the mapped text for that value

#### Scenario: Conditional map selects source input
- **WHEN** a `conditionalMap` condition equals its configured value
- **THEN** the rule uses the `then` input id, otherwise it uses the `else` input id

#### Scenario: Literal rule returns configured text
- **WHEN** a `literal` rule is evaluated
- **THEN** it returns its configured text without reading input state

### Requirement: Missing input prompts are generated uniformly
Output configuration SHALL NOT contain `missing`; the program SHALL generate missing-input prompts from the owning mechanic title and left/right option text.

#### Scenario: Missing direct input
- **WHEN** a rule references a valid input id that has no submitted value
- **THEN** output text includes `缺少输入：<mechanic title>（<left text> / <right text>）`

#### Scenario: Missing condition input
- **WHEN** a conditional rule's condition input has no submitted value
- **THEN** output text includes the generated missing-input prompt for the condition input

### Requirement: Core Kefka timeline outputs
The official configuration SHALL encode the core output rules at `01:09`, `01:18`, `01:24`, `01:34`, `01:42`, and `01:48`.

#### Scenario: First Chaos combined output
- **WHEN** the `01:09` output is evaluated
- **THEN** it chooses `chaos1-truth` if `chaos1-duration` is `short`, otherwise `chaos2-truth`, mapping `true` to `雷出 · 闲静` and `false` to `水出 · 闲动`, and also maps `chaos1-truth` to `眼静` or `眼动`

#### Scenario: Exdeath first element output
- **WHEN** the `01:24` output is evaluated
- **THEN** it chooses `exdeath1-truth` if `exdeath1-element` is `fire`, otherwise `exdeath2-truth`, mapping `true` to `钢铁` and `false` to `月环`

#### Scenario: Kefka combined output
- **WHEN** the `01:48` output is evaluated
- **THEN** it displays Kefka thunder and ice truth values and evaluates the water/fire Exdeath branch mapping to `月环` or `钢铁`

### Requirement: Output text uses readable Chinese
The output evaluator and official output rules SHALL return readable Chinese strings for player-facing output.

#### Scenario: Official output strings are not mojibake
- **WHEN** official output rules are evaluated
- **THEN** returned lines contain readable Chinese and no common mojibake markers

#### Scenario: Missing input prompt is readable
- **WHEN** an output references a valid input id that has no submitted value
- **THEN** output text includes a readable prompt in the form `缺少输入：<mechanic title>（<left text> / <right text>）`

### Requirement: Output rules support input combinations

The system SHALL support `comboMap` output rules that map ordered combinations of accepted input values to one output line.

#### Scenario: Two true/false inputs produce four outputs

- **GIVEN** a `comboMap` references two inputs
- **AND** both inputs have been accepted
- **WHEN** output rules are evaluated
- **THEN** the accepted values are joined in configured order
- **AND** the matching map text is returned

#### Scenario: Combination input is missing

- **GIVEN** a `comboMap` references multiple inputs
- **AND** one referenced input is missing
- **WHEN** output rules are evaluated
- **THEN** a missing-input prompt is returned for the first missing input

#### Scenario: Combination map is incomplete

- **GIVEN** a `comboMap` does not include every combination of referenced input option values
- **WHEN** timeline config validation runs
- **THEN** validation fails

