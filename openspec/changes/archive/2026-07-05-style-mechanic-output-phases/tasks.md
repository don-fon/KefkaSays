## 1. Planning

- [x] 1.1 Validate the OpenSpec change before implementation.

## 2. Core Phase State

- [x] 2.1 Add shared display phase state for mechanics and outputs.
- [x] 2.2 Compute mechanic card phase in timeline display service.
- [x] 2.3 Compute output entry phase in output lifecycle tracker.

## 3. WPF Styling

- [x] 3.1 Expose phase style values from mechanic and output view models.
- [x] 3.2 Add phase-specific mechanic card styles.
- [x] 3.3 Add phase-specific output item styles with current output emphasis.

## 4. Tests

- [x] 4.1 Add focused core tests for mechanic and output phases.
- [x] 4.2 Add focused App tests for phase style values.

## 5. Verification

- [x] 5.1 Validate the OpenSpec change with `openspec validate style-mechanic-output-phases --strict --no-interactive`.
- [x] 5.2 Run the automated test suite.

## 6. Pending Post-Resolve Inputs

- [x] 6.1 Keep resolved mechanic cards current while an enabled mechanic input remains incomplete.
- [x] 6.2 Extend mechanic card retention from late post-resolve input completion.
- [x] 6.3 Add focused tests and rerun validation.
