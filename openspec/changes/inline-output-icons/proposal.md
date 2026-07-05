## Why

Some output events are self-explanatory from their buff icons. Rendering a separate title above the icons and text wastes vertical space and makes the output harder to scan.

## What Changes

- Allow output cards to omit the title without leaving empty visual space.
- Render output buff icons inline with the output text.

## Impact

- Affects `OutputRegionControl.xaml` layout.
- No timeline config schema changes.
