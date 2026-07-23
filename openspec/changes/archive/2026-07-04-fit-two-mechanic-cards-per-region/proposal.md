## Why

The default overlay height gives each quadrant too little vertical space to show two mechanic cards, even though the timeline display is configured for `display.maxCardsPerRegion = 2`.

## What Changes

- Increase the default overlay shell height so each quadrant has enough vertical space for two mechanic cards.
- Compact mechanic-region title, card, and button spacing to reduce vertical pressure.
- Add focused layout tests to guard the default shell height and compact mechanic card styling.

## Capabilities

### New Capabilities
- `mechanic-region-display`: The default overlay layout supports two visible mechanic cards per mechanic region.

### Modified Capabilities
- None.

## Impact

- Affects WPF shell dimensions and shared overlay styles.
- No changes to timeline logic, input ordering, or output rules.
