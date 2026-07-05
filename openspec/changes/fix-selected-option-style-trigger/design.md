## Context

The selected option style currently depends on `Button.Tag` being equal to `True`. Since `Tag` is an object property, the style trigger can fail to match the boolean value supplied by the binding.

## Goals / Non-Goals

**Goals:**
- Make selected option styling reliably trigger.
- Keep active-input highlight behavior unchanged.
- Keep selected side state testable.

**Non-Goals:**
- No new visual redesign.
- No input behavior changes.

## Decisions

- Add `LeftOptionState` and `RightOptionState` string properties to `InputRowViewModel`.
- Use the string value `Selected` for the selected side and an empty string otherwise.
- Update WPF triggers to match `Tag="Selected"`.

## Risks / Trade-offs

- String trigger values are less type-rich than an enum; mitigation: the values are private to the view model/XAML boundary and covered by tests.
