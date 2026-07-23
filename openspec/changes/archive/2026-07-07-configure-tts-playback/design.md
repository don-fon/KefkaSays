## Design

`repeatCount` is the total number of times each callout is spoken. A value of `2` preserves the current behavior of speaking each output twice.

`repeatIntervalSeconds` is the delay between repeated callouts. A value of `0` repeats immediately.

`volume` maps directly to SAPI `SpVoice.Volume` and is validated in the inclusive range `0..100`.
