## Why

Some outputs depend on the combination of multiple prior input values. Expressing four outcomes from two true/false inputs currently requires multiple independent output lines or awkward conditional chains.

## What Changes

- Add a `comboMap` output rule type.
- Let `comboMap` specify ordered `inputs` and a map keyed by joined input values.
- Update `output-0148-thunder-ice` to use a two-input combination rule.

## Impact

- Affects output rule model, evaluator, validator, official timeline config, and tests.
