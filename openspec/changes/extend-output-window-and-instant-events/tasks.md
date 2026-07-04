## 1. Planning

- [x] 1.1 Validate the OpenSpec change before implementation.

## 2. Timeline Configuration

- [x] 2.1 Extend official output display settings to 10 seconds before and 5 seconds after target time.
- [x] 2.2 Add literal output entries for non-cast judgement events.
- [x] 2.3 Add literal event text to existing decision outputs where the judgement and decision share a target time.

## 3. Tests

- [x] 3.1 Update output lifecycle tests for the extended visibility window.
- [x] 3.2 Update output rule tests for instant-event literal lines.
- [x] 3.3 Update config validation tests for required instant-event output entries.

## 4. Verification

- [x] 4.1 Validate the OpenSpec change with `openspec validate extend-output-window-and-instant-events --strict --no-interactive`.
- [x] 4.2 Run the automated test suite.
