## Design

The overlay shell receives both output channel services:

- `OutputTtsService` for the existing TTS toggle.
- `OutputGameTextService` for a new `TXT` toggle.

The new checkbox uses the existing compact toggle style and sits to the left of the TTS toggle in the top-right chrome. It changes only runtime state and does not write the config file.
