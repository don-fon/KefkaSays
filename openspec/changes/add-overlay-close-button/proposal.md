## Why

The overlay is borderless and hidden from the taskbar, so users need an explicit in-overlay way to close the application without relying on external window controls.

## What Changes

- Add a compact close button to the overlay shell.
- Route close through normal WPF application shutdown so existing cleanup and session logging still run.

## Impact

- Affects `OverlayShellWindow.xaml`, `OverlayShellWindow.xaml.cs`, and overlay styling/tests.
