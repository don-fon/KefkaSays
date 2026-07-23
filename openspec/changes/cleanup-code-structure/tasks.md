## 1. Specification

- [x] 1.1 Require global keyboard hook callbacks to dispatch work without running logging/business operations inline.
- [x] 1.2 Require simplified input timing to avoid obsolete scheduled correction paths.
- [x] 1.3 Require validation scripts to validate active OpenSpec changes.

## 2. Implementation

- [x] 2.1 Dispatch keyboard submissions onto the WPF dispatcher from the app layer.
- [x] 2.2 Remove obsolete timeline correction scheduling and unused synchronizer state.
- [x] 2.3 Remove unused debug/settings windows and dead view-model code.
- [x] 2.4 Update tests and scripts for the simplified structure.

## 3. Verification

- [x] 3.1 Run strict OpenSpec validation.
- [x] 3.2 Run focused and full automated tests.
