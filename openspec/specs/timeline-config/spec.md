# timeline-config Specification

## Purpose
This specification captures timeline configuration schema, official Kefka timeline data, and input window behavior for KefkaSays.

## Requirements

### Requirement: Official config uses the corrected Kefka timeline
The official `Config/timeline.jsonc` SHALL contain the corrected Kefka timeline sequence from `00:00` through `01:58`, including Kefka, Chaos, Exdeath, and global output events.

#### Scenario: Corrected opening mechanics load
- **WHEN** the official timeline config is loaded
- **THEN** it contains Kefka `闹哄哄魂击` from `00:00.000` to `00:05.000`, Kefka `玄乎乎魔法1` from `00:09.000` to `00:14.000`, and Chaos `大十字1` from `00:10.000` to `00:19.000`

#### Scenario: Corrected late mechanics load
- **WHEN** the official timeline config is loaded
- **THEN** it contains `魔法放出` from `01:41.000` to `01:48.000`, `混沌之水` at `01:52.000`, and the `制裁之光 / 扑腾腾究极` event at `01:58.000`

### Requirement: Official config uses readable Chinese user-facing text
The official timeline configuration SHALL use readable Chinese text for region titles, mechanic titles, input option text, and output rule text.

#### Scenario: Region and option text are readable
- **WHEN** the official timeline config is loaded
- **THEN** the Exdeath region title is `艾克斯迪司` and truth input options render as `真 / 假`

#### Scenario: Output text is readable
- **WHEN** output rules for the official timeline are evaluated
- **THEN** generated player-facing output lines use readable Chinese such as `雷出 · 闲静`, `水出 · 闲动`, `钢铁`, and `月环`

### Requirement: Corrected decision outputs remain data-driven
The official timeline configuration SHALL express the corrected `01:09`, `01:24`, `01:34`, and `01:48` player outputs through output rules that reference recorded inputs.

#### Scenario: First water-lightning output uses the selected Grand Cross input
- **WHEN** `chaos1-duration` is `short`
- **THEN** the `01:09.000` output maps `chaos1-truth`

#### Scenario: First fire placement output uses the selected Exdeath input
- **WHEN** `exdeath1-element` is `fire`
- **THEN** the `01:24.000` output maps `exdeath1-truth`

#### Scenario: Magic release output includes stored Kefka inputs
- **WHEN** the `01:48.000` output is evaluated
- **THEN** it includes lines derived from both `kefka-thunder` and `kefka-ice`

### Requirement: Inputs can be enabled before their anchor time
Each configured input MAY declare `earlyEnableSeconds`; when present, the input SHALL become eligible at `enableAt - earlyEnableSeconds` while retaining `enableAt` as the input anchor time.

#### Scenario: Ordered input opens early
- **WHEN** the next incomplete input has `enableAt` `00:19.000` and `earlyEnableSeconds` `5`
- **THEN** it can become the current input at logical time `00:14.000`

#### Scenario: Missing early window preserves existing behavior
- **WHEN** an input omits `earlyEnableSeconds`
- **THEN** it does not become eligible before its `enableAt` time

### Requirement: Early inputs preserve global ordering
Early input availability SHALL NOT allow a later-order input to be submitted before an earlier incomplete input.

#### Scenario: Later early input waits for earlier input
- **WHEN** an order 4 input is inside its early window but order 3 is incomplete and eligible
- **THEN** the current input remains order 3

### Requirement: Early input does not change sync anchor semantics
Sync correction SHALL continue to use `enableAt` as the theoretical anchor for accepted inputs, regardless of `earlyEnableSeconds`.

#### Scenario: Correction anchor remains enableAt
- **WHEN** an input is accepted during its early window
- **THEN** sync correction treats the input's configured `enableAt` as its anchor time

### Requirement: Single JSONC timeline configuration
The system SHALL load mechanics, outputs, clock settings, hotkeys, sync settings, display settings, regions, TTS, and image settings from one `Config/timeline.jsonc` file.

#### Scenario: Default config contains expected top-level sections
- **WHEN** `Config/timeline.jsonc` is loaded
- **THEN** it contains `version`, `name`, `clock`, `hotkeys`, `sync`, `display`, `regions`, `mechanics`, `outputs`, `tts`, and `images`

### Requirement: Startup configuration validation
The system SHALL validate the timeline configuration before allowing a combat session to run.

#### Scenario: Unknown output input reference blocks startup
- **WHEN** an output rule references an input id that does not exist
- **THEN** validation fails before the app enters an active combat session

#### Scenario: Duplicate input ids block startup
- **WHEN** two input entries use the same `id`
- **THEN** validation fails before the app enters an active combat session

### Requirement: Input ids are stable global keys
Each input `id` SHALL be globally unique and SHALL be used as runtime state key, output rule reference key, undo target, log identifier, and test identifier.

#### Scenario: Runtime stores input by id
- **WHEN** an input is accepted
- **THEN** the resulting state can be retrieved by that input id

### Requirement: Input labels are generated
Input configuration SHALL NOT require a separate `label`; display text SHALL be generated from left and right option text.

#### Scenario: Truth input renders from options
- **WHEN** an input has left text `真` and right text `假`
- **THEN** its generated display text is `真 / 假`

### Requirement: Visual tuning stays outside timeline data
The timeline configuration SHALL NOT contain pure visual parameters such as progress colors, animation thresholds, pulse speed, border thickness, font size, fade animation, or card scale ratio.

#### Scenario: Config loader ignores style-only decisions
- **WHEN** visual styles are changed
- **THEN** timeline data and output rule semantics remain unchanged

### Requirement: Official configuration text is readable UTF-8 Chinese
The official `Config/timeline.jsonc` SHALL store user-facing Chinese text as readable UTF-8, not mojibake or replacement characters.

#### Scenario: Config contains no common mojibake markers
- **WHEN** the official timeline configuration is loaded
- **THEN** region titles, mechanic titles, input option text, and output rule text contain no common mojibake markers such as `鐪`, `鍋`, `鑹`, `鍑`, or `�`

#### Scenario: Config preserves expected domain labels
- **WHEN** the official timeline configuration is loaded
- **THEN** it contains readable labels such as `艾克斯迪司`, `卡欧斯`, `凯夫卡`, `真`, `假`, `雷出 · 闲静`, `水出 · 闲动`, `月环`, and `钢铁`

### Requirement: Mechanic display windows are derived from timeline config
The system SHALL use `display.mechanicShowBeforeSeconds`, `display.mechanicKeepAfterSeconds`, and `display.maxCardsPerRegion` to choose visible mechanic cards per boss region.

#### Scenario: Future mechanic enters visible card list
- **WHEN** logical time reaches `mechanic start - mechanicShowBeforeSeconds`
- **THEN** that mechanic can appear in its region's card list

#### Scenario: Resolved mechanic remains briefly visible
- **WHEN** logical time is after a mechanic's resolve or instant time but before the keep-after window ends
- **THEN** that mechanic can remain visible as a resolved card

### Requirement: Output spans may omit title

Timeline output spans SHALL be valid without a title when their timing and content are otherwise valid.

#### Scenario: Span output uses icon and rule text

- **GIVEN** an output has `start` and `resolve`
- **AND** the output title is empty
- **AND** the output has valid rules and/or buff icons
- **WHEN** timeline config validation runs
- **THEN** validation succeeds for the titleless span

### Requirement: Timeline config loading
The system SHALL load timeline configuration without requiring top-level metadata fields.

#### Scenario: Metadata fields are not required
- **WHEN** the timeline config omits `version` and `name`
- **THEN** the config validates successfully if all behavioral settings are valid
