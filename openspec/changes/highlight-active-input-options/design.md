## Context

`InputRowViewModel` already exposes `IsActive`, and option buttons bind `IsEnabled` to that state. WPF styles can use a small view-model property to distinguish active buttons from inactive ones without touching core input coordination.

## Goals / Non-Goals

**Goals:**
- Make the actionable input row's left/right option buttons visibly highlighted.
- Keep disabled rows visually subdued.
- Keep keyboard and mouse submission paths unchanged.

**Non-Goals:**
- No animation framework changes.
- No changes to PageUp/PageDown mapping.
- No changes to core timeline rules.

## Decisions

- Add `IsHighlighted` to `InputRowViewModel` and mirror it from `IsActive`. This makes the state easy to test and bind in XAML.
- Apply the highlight through a `Button.Tag` binding and style triggers so both left and right option buttons share the same visual behavior.
- Use a brighter border/background and white foreground for highlighted buttons, with disabled buttons remaining low-opacity.

## Risks / Trade-offs

- A strong highlight could be visually noisy; mitigation: use restrained accent colors and only highlight the currently actionable row.
