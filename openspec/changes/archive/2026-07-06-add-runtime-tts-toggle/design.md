## Design

Keep the existing overlay layout unchanged. Place a compact `TTS` checkbox next to the existing window control buttons.

The app creates one `OutputTtsService` and passes it to the overlay shell. The shell initializes the checkbox from `OutputTtsService.IsEnabled` and updates that property when the user toggles it. The config value remains the startup default.
