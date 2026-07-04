## Context

`OverlayShellWindow` uses a contiguous two-by-two grid with a default height of 420px, leaving about 210px per quadrant. Mechanic regions can show two cards, but the title margin, card padding, card margin, and button height make that tight.

## Goals / Non-Goals

**Goals:**
- Make the default overlay height large enough for two mechanic cards per region.
- Reduce vertical chrome inside mechanic cards without changing interaction behavior.
- Preserve the contiguous two-by-two shell layout.

**Non-Goals:**
- No draggable layout editor.
- No scrollable mechanic cards.
- No changes to core mechanic visibility rules.

## Decisions

- Increase `OverlayShellWindow` default height to 560px and set `MinHeight` to the same value so each row has about 280px.
- Keep width unchanged to avoid changing horizontal fit and monitor placement expectations.
- Compact title margins, card padding, card margins, progress spacing, and button height to fit two cards comfortably.

## Risks / Trade-offs

- A taller overlay takes more screen space; mitigation: the window remains draggable and this matches the configured two-card display requirement.
