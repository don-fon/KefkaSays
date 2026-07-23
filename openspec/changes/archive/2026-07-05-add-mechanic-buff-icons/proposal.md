## Why

Some mechanics need to show related buff icons directly on their mechanic cards. The timeline should be able to declare these icons without adding WPF-specific behavior to core logic.

## What Changes

- Add top-level `buffIcons` mapping from buff id to relative icon path.
- Add per-mechanic `buffs` id list.
- Add per-output `buffs` id list.
- Validate that mechanic buff ids reference known icon ids and that icon paths are relative.
- Expose mechanic and output buff icon state through core display state and App view models.
- Render buff icons next to the mechanic title and inside output entries.

## Capabilities

### New Capabilities
- `mechanic-region-display`: Mechanic cards can display configured buff icons.
- `output-region-display`: Output entries can display configured buff icons.

## Impact

- Affects timeline config models, validation, mechanic display state, WPF view models, XAML, App project content items, and focused tests.
