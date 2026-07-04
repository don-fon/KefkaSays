## 1. Planning

- [x] 1.1 Validate the OpenSpec change before implementation.

## 2. Early Input Support

- [x] 2.1 Add optional `earlyEnableSeconds` to input configuration.
- [x] 2.2 Update input coordination so the current ordered input can open at `enableAt - earlyEnableSeconds`.
- [x] 2.3 Add focused core tests for early input availability, ordering, and default behavior.

## 3. Corrected Timeline Data

- [x] 3.1 Replace the official timeline config with the corrected Kefka/Chaos/Exdeath sequence and readable Chinese text.
- [x] 3.2 Update output-rule tests for corrected readable output text and decision points.
- [x] 3.3 Update config validation tests to assert readable Chinese and corrected timeline events.

## 4. Verification

- [x] 4.1 Validate the OpenSpec change with `openspec validate correct-kefka-timeline-and-early-inputs --strict --no-interactive`.
- [x] 4.2 Run the automated test suite.
