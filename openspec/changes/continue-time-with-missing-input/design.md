## Design

The app timer will no longer call the overdue-input hold path. The clock remains running after the first valid input unless reset or closed.

`TimelineDisplayService` already treats mechanics with pending enabled inputs as visible and current, independent of their normal keep-after window. This behavior becomes the mechanism for keeping options on screen while time advances.

The old hold method is removed from `InputCoordinator` to prevent future callers from reintroducing freeze behavior.
