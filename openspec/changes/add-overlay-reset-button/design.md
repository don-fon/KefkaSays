## Design

The reset button lives in the existing top-right shell chrome beside TTS, minimize, and close. It uses the same compact button styling family to avoid taking layout space from the four timeline regions.

Click handling remains in the WPF shell, but the actual reset operation is injected as a `Func<Task>`. This keeps the shell from owning core timeline reset behavior while still allowing it to trigger the app-level reset flow.

The app-level reset flow will:

- call `InputSubmissionService.ResetAsync(AutoResetReason.Manual)`;
- call `OutputLifecycleTracker.Reset()`.

Automatic resets will reuse the same app-level helper with their existing reason.
