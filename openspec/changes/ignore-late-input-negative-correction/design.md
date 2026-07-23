## Design

`TimelineSynchronizer.CalculateCorrection` will no longer return a negative correction when observed input time is later than its expected window. Late submissions are treated as state corrections only.

Early inputs can still fast-forward to their configured sync anchor through the existing `FastForwardEarlyInput` path in `InputCoordinator`.
