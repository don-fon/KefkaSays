## Design

The app returns to normal WPF shutdown semantics:

- close button calls `Application.Current.Shutdown()`;
- `OnExit` disposes managed/native services;
- `base.OnExit(e)` completes the shutdown path.

This change intentionally does not solve stale already-running processes. Those need to be ended externally once. It removes the launch-blocking behavior caused by the mutex.
