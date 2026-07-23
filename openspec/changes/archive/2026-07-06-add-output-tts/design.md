## Design

Use the existing output lifecycle `Triggered` flag as the TTS trigger source. This ensures each output is spoken once per timeline run and resets with the existing output tracker reset path.

The app layer owns speech playback through Windows SAPI. Core remains independent from WPF controls and platform speech APIs. The timeline config supplies `tts.enabled` and `tts.excludedOutputIds`.

TTS text is built from the output rule lines shown in the overlay. Empty lines are ignored. Excluded outputs are skipped by id.
