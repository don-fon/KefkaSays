## 1. Planning

- [x] 1.1 Validate the OpenSpec change before implementation.

## 2. Core Timeline Display

- [x] 2.1 Add framework-independent mechanic card and input row state models.
- [x] 2.2 Implement a timeline display service that returns visible cards per region with progress and resolved state.
- [x] 2.3 Add core tests for progress and multi-card visibility.

## 3. WPF Region Refactor

- [x] 3.1 Replace single-row `MechanicRegionViewModel` state with card and input-row view models.
- [x] 3.2 Update `MechanicRegionControl` to render an items list of cards with progress bars and option buttons.
- [x] 3.3 Ensure buttons display configured option text with PageUp/PageDown hints.
- [x] 3.4 Refresh card progress on the existing timer after the first valid input starts the clock.

## 4. Verification

- [x] 4.1 Add WPF/view-model tests for option-button text and multi-card region output.
- [x] 4.2 Run `openspec validate refactor-mechanic-region-timeline-display --strict --no-interactive`.
- [x] 4.3 Run build and automated tests.
- [x] 4.4 Start the app once to verify the connected panel opens.

## 5. Interaction Fixes

- [x] 5.1 Remove PageUp/PageDown prefixes from mechanic option button labels.
- [x] 5.2 Prevent overlay drag handling from consuming mechanic option button clicks.
- [x] 5.3 Validate OpenSpec and run build/tests after the interaction fix.
- [x] 5.4 Preserve button view-model identity across timer refreshes and verify interactive submission.
