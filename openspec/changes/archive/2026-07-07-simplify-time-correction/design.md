## Design

`TimelineSynchronizer.CalculateCorrection` returns the full desired correction once an input is outside its allowed sync window.

`FightClock.ScheduleCorrection` applies the correction immediately to the clock offset. Existing monotonic protection still prevents displayed logical time from moving backward; a negative correction causes the clock to pause until real time catches up.

The remaining sync settings are:
- `enabled`
- `maxInputDelaySeconds`
