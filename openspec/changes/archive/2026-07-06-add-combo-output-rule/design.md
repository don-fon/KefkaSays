## Context

Existing output rules support `literal`, single-input `map`, and two-branch `conditionalMap`. They do not directly encode a Cartesian product of multiple inputs.

## Approach

- Extend `OutputRuleConfig` with `Inputs`.
- Add `comboMap` evaluator logic:
  - if any referenced input is missing, return that input's missing prompt
  - otherwise join accepted values with `|`
  - return the mapped text for that key
- Validate that all referenced inputs exist and every combination of their left/right values has a map entry.

## Risks

- Map keys are stringly typed. Validation mitigates common mistakes by checking complete key coverage.
