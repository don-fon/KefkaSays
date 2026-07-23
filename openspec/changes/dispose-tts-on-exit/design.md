## Design

`OutputTtsService` becomes disposable and owns a shutdown `CancellationTokenSource`.

When disposed, it cancels pending repeat delays and disposes the underlying speech implementation when available. The SAPI implementation purges queued async speech before releasing the COM object.

`App` stores the TTS service in a field and disposes it in `OnExit` before log shutdown. The close button continues to call `Application.Current.Shutdown()`, which reaches `OnExit`.
