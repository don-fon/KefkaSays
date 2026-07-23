## Context

Output cards currently render progress, title, buff icons, and output text as separate vertical rows. Empty titles collapse, but icons still occupy their own row.

## Approach

- Keep the optional title row for outputs that need it.
- Place buff icons and output text inside a single horizontal grid row.
- Hide the icon host when an output has no icons.

## Risks

- Very long output text has less horizontal room when icons are present. Existing wrapping still handles multi-line text.
