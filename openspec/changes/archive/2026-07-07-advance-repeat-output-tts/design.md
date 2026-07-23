## Design

Reuse the existing `OutputDisplayState.Triggered` signal as the single TTS trigger. Change its threshold from output target/resolve time to `target - tts.countdownSeconds`.

The output lifecycle tracker still records each output id in the same triggered set, so each output produces one trigger per run. The app TTS service repeats the spoken text by queueing the same text twice when that trigger appears.
