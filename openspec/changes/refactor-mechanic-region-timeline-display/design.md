## Context

The application currently has valid core input/output logic, but the WPF region view model collapses all timeline state into `CurrentInputText`, `HasActiveInput`, and two generic commands. That shape cannot show cast progress, previous/next mechanics, or multiple cards.

## Goals / Non-Goals

**Goals:**

- Introduce a core display projection that turns `TimelineConfig`, `FightState`, active input, and logical time into mechanic cards.
- Keep WPF controls passive: controls bind to view models and call commands, while card state comes from core/app services.
- Render option text directly on buttons.
- Show current and nearby mechanics simultaneously when they are within configured display windows.

**Non-Goals:**

- Perfect final visual styling.
- Full animation/highlight polish.
- Pixel-level UI automation.

## Decisions

- Add `MechanicCardState` and `InputRowState` in core models.
  These states are UI-ready but framework-independent: title, progress, resolved/active flags, input rows, button text, and command eligibility.

- Add `TimelineDisplayService` in core.
  It computes visible mechanics per region using `display.mechanicShowBeforeSeconds`, `display.mechanicKeepAfterSeconds`, `display.maxCardsPerRegion`, and current logical time. Instant mechanics get a small visibility window around `at`; cast mechanics compute progress from `start` to `resolve`.

- Let the app view model wrap core card state with commands.
  `MechanicRegionViewModel` exposes an observable collection of `MechanicCardViewModel`, each card exposes `InputRowViewModel`s. Mouse commands still call `InputSubmissionService.SubmitAsync`, which calls the shared coordinator.

- Display button content as `PageUp  真` and `PageDown  假`.
  The actual option text is on the button, and the hotkey hint is a prefix rather than a separate label.

## Risks / Trade-offs

- The first pass will use fixed card heights and compact typography. Mitigation: tests cover function, and visual tuning can follow.
- Instant mechanics have no duration. Mitigation: display them with a narrow computed window using configured show/keep settings.
