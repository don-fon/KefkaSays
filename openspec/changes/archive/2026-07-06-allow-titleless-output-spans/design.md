## Context

`OutputConfig.Title` defaults to an empty string. The output region XAML collapses the title row when the title is empty. `TimelineConfigValidator` still requires span outputs to have a title.

## Approach

- Remove the span-title-specific validation error.
- Preserve validation of `start`, `resolve`, rules, and buff icon references.
- Add a regression test that a span with an empty title and a buff validates.

## Risks

- A titleless output with only vague rule text may be harder to read. This is timeline authoring responsibility.
