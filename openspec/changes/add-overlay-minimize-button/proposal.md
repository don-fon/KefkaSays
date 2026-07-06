## Why

The borderless overlay has no native window controls, so users need an in-overlay way to temporarily minimize it without closing the application.

## What Changes

- Add a compact minimize button next to the existing close button.
- Route minimize through normal WPF window state handling.

## Impact

- Affects `OverlayShellWindow.xaml`, `OverlayShellWindow.xaml.cs`, overlay styles, and structure tests.
