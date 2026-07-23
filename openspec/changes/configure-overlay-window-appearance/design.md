## Design

Treat XAML width and height as design-time fallbacks. At runtime, `OverlayShellWindow` receives `DisplayConfig` and applies:

- `Width = display.overlayWidth`
- `Height = display.overlayHeight`
- `MinHeight = display.overlayHeight`
- `Opacity = display.overlayOpacity`

Opacity uses WPF's standard `0.0..1.0` range.
