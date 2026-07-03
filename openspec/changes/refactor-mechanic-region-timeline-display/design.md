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

- Display button content as the configured option text only, such as `真` and `假`.
  Keyboard bindings remain configured globally, but mechanic cards do not prefix button labels with hotkey names.

- Keep overlay dragging away from interactive controls.
  The shell window can still be dragged from passive panel areas, but mouse events originating inside a button are left to the button so click commands submit input normally.

- Preserve mechanic card and input row view-model instances during timer refreshes when the card structure is unchanged.
  Progress and active/completed flags update in place so a physical mouse down/up sequence is not interrupted by rebuilding the button control tree.

## Risks / Trade-offs

- The first pass will use fixed card heights and compact typography. Mitigation: tests cover function, and visual tuning can follow.
- Instant mechanics have no duration. Mitigation: display them with a narrow computed window using configured show/keep settings.
