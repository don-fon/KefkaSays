## Design

The app owns a named mutex for the process lifetime. If another instance already owns the mutex, startup returns immediately after requesting shutdown.

`OnExit` continues to dispose resources in the current order:

- global input hook;
- refresh timer;
- TTS resources;
- session log state and writer.

After `base.OnExit(e)`, the app calls `Environment.Exit(e.ApplicationExitCode)` as a final process-exit guard. This is intentionally last so normal cleanup still has a chance to run first.

Existing stale processes must still be killed manually once, because code changes cannot affect already-running old binaries.
