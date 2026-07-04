## ADDED Requirements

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
