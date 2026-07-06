## Design

Place the close button as an overlay element in the shell root grid with a high z-index and top-right alignment. This keeps the four combat regions in the existing contiguous 2x2 grid.

The button invokes `Application.Current.Shutdown()` from the shell code-behind. This uses the existing `App.OnExit` path for global hook disposal, timer shutdown, and session log finalization.
