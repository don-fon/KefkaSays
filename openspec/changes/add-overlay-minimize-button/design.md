## Design

Place the minimize button beside the close button as an overlay element in the shell root grid with a high z-index and top-right alignment. The existing combat region grid remains unchanged.

The button sets the shell `WindowState` to `Minimized`. It does not shut down the application and does not reset timeline state.

The overlay is shown in the taskbar so a minimized borderless window has a standard restore entry.
